using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Piecewise_linear_regression_estimation
{
    internal class ONLR
    {
        private static List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();
        private static List<double> data_y_res = new List<double>();
        private static double elapsedTime;
        private static List<int> nodes = new List<int>();

        public static void LoadData(List<double> x, List<double> y, int _q)
        {
            if (x.Count == 0 || y.Count == 0)
                return;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            var slr_statistic = SLRStatistic(x, y, _q);
            stopwatch.Stop();
            elapsedTime = stopwatch.Elapsed.TotalMilliseconds;
            stopwatch.Reset();
            nodes.Clear();
            nodes.Add(0);
            nodes.Add((int)slr_statistic["k"]);
            nodes.Add(x.Count - 1);
            coefficients.Clear();
            coefficients.Add(new Tuple<double, double>(slr_statistic["B1"], slr_statistic["A1"]));
            coefficients.Add(new Tuple<double, double>(slr_statistic["A1"] * x[(int)slr_statistic["k"]] + slr_statistic["B1"] - slr_statistic["A2"] * x[(int)slr_statistic["k"]], slr_statistic["A2"]));
            CalculatePiecewiseLinearRegression(x, x[(int)slr_statistic["k"]]);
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
        public static void CalculatePiecewiseLinearRegression(
            List<double> data_x,
            double breakpoint)
        {
            if (coefficients == null || coefficients.Count != 2)
                throw new ArgumentException("Exactly two coefficients required (for left and right segments)");
            data_y_res.Clear();
            foreach (double x in data_x)
            {
                bool isLeftSegment = x <= breakpoint;
                int segmentIndex = isLeftSegment ? 0 : 1;

                var (a, b) = coefficients[segmentIndex];
                double y = a + b * x;

                data_y_res.Add(y);
            }
        }
        private static Dictionary<string, double> SLRStatistic(List<double> _data_x, List<double> _data_y, int _q)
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
            int temp;
            if (N >= 4)
            {
                temp = 0;
            }
            else
            {
                temp = 1;
            }
            beg = _q + 1;
            end = N - _q;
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

                double S_resid = (_data_y.Take(k + 1).Zip(_data_x.Take(k + 1), (y, x) => Math.Pow(y - A1 * x - B1, 2)).Sum() + _data_y.GetRange(k + 1, N - k - 1).Zip(_data_x.GetRange(k + 1, N - k - 1), (y, x) => Math.Pow(y - A2 * (x - b) - A1 * b - B1, 2)).Sum()) / (N - 3 + temp);
                if (result["S_resid"] > S_resid)
                {
                    result["S_resid"] = S_resid;
                    result["A1"] = A1;
                    result["B1"] = B1;
                    result["A2"] = A2;
                    result["k"] = k;
                }
            }
            return result;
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
