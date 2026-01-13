using MathNet.Numerics;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.Statistics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Оцінювання_кусково_лінійної_регресіі;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Permutation_Test_Experiment
{
    internal class SLRAuto
    {
        private static List<double> data_x = new List<double>();
        private static List<double> data_y = new List<double>();
        private static List<int> nodes = new List<int>();
        private static List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();
        private static double elapsedTime;
        private static List<double> data_y_res = new List<double>();
        public static void SetData(List<double> _data_x, List<double> _data_y, int _q)
        {
            if (_data_x.Count == 0)
                return;
            data_x.Clear();
            data_y.Clear();
            data_x = _data_x.ToList();
            data_y = _data_y.ToList();
            nodes.Clear();
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            FormingNodesList(_q);
            nodes.Add(0);
            nodes.Add(data_x.Count - 1);
            nodes.Sort();
            OptimizeNodes(data_x, data_y);
            coefficients.Clear();
            List<double> x_values = nodes.Select(i => data_x[i]).ToList();
            x_values = SLRPermutation.ReduceJoinpoints(_data_x.ToArray(), _data_y.ToArray(), x_values);
            nodes = x_values.Select(i => data_x.IndexOf(i)).ToList();
            coefficients = FindParamSplk(data_x, data_y, nodes);
            stopwatch.Stop();
            elapsedTime = stopwatch.Elapsed.TotalMilliseconds;
            stopwatch.Reset();
            CalculatePiecewiseLinearRegression(x_values);
        }

        public static List<Tuple<double, double>> GetCoefficients()
        {
            return coefficients;
        }

        public static List<int> GetNodes()
        {
            return nodes;
        }

        public static List<double> GetYRes()
        {
            return data_y_res;
        }

        public static double GeteLapsedTime()
        {
            return elapsedTime;
        }

        public static void CalculatePiecewiseLinearRegression(List<double> breakpoints)
        {
            data_y_res.Clear();
            int l = 0;
            for (int i = 0; i < data_x.Count; i++)
            {
                if (data_x[i] > breakpoints[l + 1])
                {
                    l++;
                }
                data_y_res.Add(coefficients[l].Item1 + coefficients[l].Item2 * data_x[i]);
            }
            
        }

        private static Dictionary<string, double> SLRStatistic(List<double> _data_x, List<double> _data_y, int _q, int u_node = -1)
        {
            int N = _data_x.Count;
            Dictionary<string, double> result = new Dictionary<string, double>(){
                { "S_resid", double.MaxValue },
                { "A1", -1 },
                { "B1", -1 },
                { "A2", -1 },
                { "k", -1 }
            };
            int beg;
            int end;
            if (_q == -1)
            {
                beg = _data_x.IndexOf(data_x[u_node]);
                end = beg + 1;
            }
            else
            {
                beg = _q + 1;
                end = N - _q;
            }
            for (int k = beg; k < end; k++)
            {
                double b = _data_x[k];

                double a11 = _data_x.Take(k + 1).Select(x => x * x).Sum() + Math.Pow(b, 2) * (N - k - 1);
                double a12 = _data_x.Take(k + 1).Sum() + b * (N - k - 1);
                double a13 = b * _data_x.GetRange(k + 1, N - k - 1).Sum() - Math.Pow(b, 2) * (N - k - 1);
                double a22 = N;
                double a23 = _data_x.GetRange(k + 1, N - k - 1).Sum() - b * (N - k - 1);
                double a33 = _data_x.GetRange(k + 1, N - k - 1).Select(x => x * x).Sum() - 2 * b * _data_x.GetRange(k + 1, N - k - 1).Sum() + Math.Pow(b, 2) * (N - k - 1);

                double r1 = _data_y.Take(k + 1).Zip(_data_x.Take(k + 1), (y, x) => y * x).Sum() + b * _data_y.GetRange(k + 1, N - k - 1).Sum();
                double r2 = _data_y.Sum();
                double r3 = _data_y.GetRange(k + 1, N - k - 1).Zip(_data_x.GetRange(k + 1, N - k - 1), (y, x) => y * x).Sum() - b * _data_y.GetRange(k + 1, N - k - 1).Sum();

                var A = Matrix<double>.Build.DenseOfArray(new double[,] {
                    { a11, a12, a13 },
                    { a12, a22, a23 },
                    { a13, a23, a33 }
                });
                var R = Vector<double>.Build.Dense(new double[] { r1, r2, r3 });
                var X = A.Solve(R);
                double A1 = X[0];
                double B1 = X[1];
                double A2 = X[2];

                double S_resid = (_data_y.Take(k + 1).Zip(_data_x.Take(k + 1), (y, x) => Math.Pow(y - A1 * x - B1, 2)).Sum() + _data_y.GetRange(k + 1, N - k - 1).Zip(_data_x.GetRange(k + 1, N - k - 1), (y, x) => Math.Pow(y - A2 * (x - b) - A1 * b - B1, 2)).Sum()) / (N - 3);
                if (result["S_resid"] > S_resid)
                {
                    result["S_resid"] = S_resid;
                    result["A1"] = A1;
                    result["B1"] = B1;
                    result["A2"] = A2;
                    result["k"] = data_x.IndexOf(_data_x[k]);
                }
            }
            return result;
        }

        private static Dictionary<string, double> LRStatistic(List<double> _data_x, List<double> _data_y)
        {
            double A1 = (_data_x.Zip(_data_y, (x, y) => x * y).Mean() - _data_x.Mean() * _data_y.Mean()) / (_data_x.Select(x => x * x).Mean() - Math.Pow(_data_x.Mean(), 2));
            double A0 = _data_y.Mean() - A1 * _data_x.Mean();
            double S_resid = _data_x.Zip(_data_y, (x, y) => Math.Pow(y - A0 - A1 * x, 2)).Sum() / (_data_y.Count - 2);
            Dictionary<string, double> result = new Dictionary<string, double>(){
                { "S_resid", S_resid },
                { "A0", A0 },
                { "A1", A1 }
            };

            return result;
        }

        private static double RAdj(List<double> _data_x, List<double> _data_y, double S_resid)
        {
            double R_adj = 1 - S_resid / (_data_y.Select(y => Math.Pow(y - _data_y.Mean(), 2)).Sum() / (_data_y.Count - 1));
            return R_adj;
        }

        private static void FormingNodesList(int _q)
        {
            List<double> _data_x = data_x;
            List<double> _data_y = data_y;
            int beg = 0;
            int end = data_x.Count - 1;
            do
            {
                var slr_statistic = SLRStatistic(_data_x, _data_y, _q);
                var lr_statistic = LRStatistic(_data_x, _data_y);
                var slr_R_adj = RAdj(_data_x, _data_y, slr_statistic["S_resid"]);
                var lr_R_adj = RAdj(_data_x, _data_y, lr_statistic["S_resid"]);

                if (slr_R_adj >= lr_R_adj || Math.Abs(slr_R_adj - lr_R_adj) <= 1e-9)
                {
                    end = (int)slr_statistic["k"];
                    _data_x = data_x.GetRange(beg, end - beg + 1).ToList();
                    _data_y = data_y.GetRange(beg, end - beg + 1).ToList();
                }
                else
                {
                    if (end == data_x.Count - 1)
                    {
                        break;
                    }
                    nodes.Add(end);
                    if (nodes.Count > 2)
                    {
                        var temp_x = data_x.GetRange(nodes[nodes.Count - 3], nodes[nodes.Count - 1] - nodes[nodes.Count - 3] + 1).ToList();
                        var temp_y = data_y.GetRange(nodes[nodes.Count - 3], nodes[nodes.Count - 1] - nodes[nodes.Count - 3] + 1).ToList();
                        slr_statistic = SLRStatistic(temp_x, temp_y, -1, nodes[nodes.Count - 2]);
                        lr_statistic = LRStatistic(temp_x, temp_y);
                        slr_R_adj = RAdj(temp_x, temp_y, slr_statistic["S_resid"]);
                        lr_R_adj = RAdj(temp_x, temp_y, lr_statistic["S_resid"]);
                        if (slr_R_adj <= lr_R_adj || Math.Abs(slr_R_adj - lr_R_adj) <= 1e-2)
                        {
                            nodes.RemoveAt(nodes.Count - 2);
                        }
                    }
                    beg = end;
                    end = data_x.Count - 1;
                    _data_x = data_x.GetRange(beg, end - beg + 1).ToList();
                    _data_y = data_y.GetRange(beg, end - beg + 1).ToList();
                    if (end - beg + 1 < _q * 2)
                    {
                        break;
                    }
                }
            } while (true);
        }

        private static List<Tuple<double, double>> FindParamSplk(List<double> data_x, List<double> data_y, List<int> nodes)
        {
            if (nodes == null || nodes.Count == 0)
                throw new ArgumentException("Nodes cannot be null or empty.");

            List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();

            int firstStart = nodes[0];
            int firstEnd = nodes[1] + 1;
            var firstSegmentX = data_x.GetRange(firstStart, firstEnd - firstStart);
            var firstSegmentY = data_y.GetRange(firstStart, firstEnd - firstStart);

            if (firstSegmentX.Count < 2)
            {
                throw new ArgumentException("First segment must contain at least 2 points.");
            }

            var firstRegression = Fit.Line(firstSegmentX.ToArray(), firstSegmentY.ToArray());
            double a_prev = firstRegression.Item1;
            double b_prev = firstRegression.Item2;
            coefficients.Add(new Tuple<double, double>(a_prev, b_prev));

            for (int i = 1; i < nodes.Count - 1; i++)
            {
                int start = nodes[i];
                int end = nodes[i + 1] + 1;
                var segmentX = data_x.GetRange(start, end - start);
                var segmentY = data_y.GetRange(start, end - start);

                if (segmentX.Count < 2)
                {
                    continue;
                }

                double v_prev = data_x[nodes[i]];

                var currentRegression = Fit.Line(segmentX.ToArray(), segmentY.ToArray());
                double b_j = currentRegression.Item2;

                double a_j = a_prev + (b_prev - b_j) * v_prev;

                coefficients.Add(new Tuple<double, double>(a_j, b_j));

                a_prev = a_j;
                b_prev = b_j;
            }

            return coefficients;
        }

        static private void OptimizeNodes(List<double> x, List<double> y)
        {
            bool changed = true;

            while (changed)
            {
                changed = false;
                int n = 1;

                while (n < nodes.Count - 1 && nodes.Count > 2)
                {
                    List<Tuple<double, double>> coefficients = FindParamSplk(x, y, nodes);
                    double R2 = R2AdjSplk(x, y, nodes, coefficients.Select(c => c.Item1).ToArray(), coefficients.Select(c => c.Item2).ToArray());

                    List<int> nodesNew = nodes.Take(n).Concat(nodes.Skip(n + 1)).ToList();
                    coefficients = FindParamSplk(x, y, nodesNew);
                    double R2New = R2AdjSplk(x, y, nodesNew, coefficients.Select(c => c.Item1).ToArray(), coefficients.Select(c => c.Item2).ToArray());

                    if (R2New >= R2 || Math.Abs(R2New - R2) < 1e-9)
                    {
                        nodes = nodesNew;
                        changed = true;
                    }
                    else
                    {
                        n++;
                    }
                }
            }
        }

        static private double R2AdjSplk(List<double> x, List<double> y, List<int> nodes, double[] a1, double[] b)
        {
            int n = x.Count;
            int k = nodes.Count;
            int l = 0;
            double y_avrg = y.Average();

            double[] yPred = new double[n];
            for (int i = 0; i < n; i++)
            {
                if (x[i] > x[nodes[l + 1]])
                {
                    l++;
                }
                yPred[i] = a1[l] + b[l] * x[i];
            }

            double ssTotal = 0;
            double ssResidual = 0;
            for (int i = 0; i < n; i++)
            {
                ssTotal += Math.Pow(y[i] - y_avrg, 2);
                ssResidual += Math.Pow(y[i] - yPred[i], 2);
            }

            double r2 = 1.0 - (ssResidual / ssTotal);

            return 1.0 - (1.0 - r2) * (n - 1.0) / (n - k - 2.0);
        }

        public static (double R2, double RMSE) EvaluateModel(double[] xValues, double[] yValues)
        {
            if (xValues.Length != yValues.Length)
                throw new ArgumentException("xValues and yValues must have the same length.");

            double meanY = yValues.Average();

            double sse = 0;
            double sst = 0;

            for (int i = 0; i < yValues.Length; i++)
            {
                double residual = yValues[i] - data_y_res[i];
                sse += residual * residual;

                double totalDeviation = yValues[i] - meanY;
                sst += totalDeviation * totalDeviation;
            }

            double r2 = 1 - (sse / sst);

            double rmse = Math.Sqrt(sse / yValues.Length);

            return (R2: r2, RMSE: rmse);
        }

        public static (List<double> LowerBounds, List<double> UpperBounds) GetConfidenceBands(
            double[] xValues,
            double[] yValues,
            double confidenceLevel = 0.95)
        {
            if (xValues.Length != yValues.Length)
                throw new ArgumentException("xValues and yValues must have the same length.");

            int n = xValues.Length;

            double[] residuals = yValues.Zip(data_y_res, (y, pred) => y - pred).ToArray();
            double se = Math.Sqrt(residuals.Sum(r => r * r) / (n - 2));

            double alpha = 1 - confidenceLevel;
            var tDistribution = new StudentT(location: 0, scale: 1, freedom: n - 2);
            double tValue = tDistribution.InverseCumulativeDistribution(1 - alpha / 2);

            double[] lowerBounds = new double[n];
            double[] upperBounds = new double[n];

            for (int i = 0; i < n; i++)
            {
                double margin = tValue * se * Math.Sqrt(1 + 1.0 / n);
                lowerBounds[i] = data_y_res[i] - margin;
                upperBounds[i] = data_y_res[i] + margin;
            }

            return (lowerBounds.ToList(), upperBounds.ToList());
        }
    }
}
