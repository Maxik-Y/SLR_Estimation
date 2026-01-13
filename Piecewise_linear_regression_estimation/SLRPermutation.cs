using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearRegression;
using MathNet.Numerics.Statistics;
using Piecewise_linear_regression_estimation;

namespace Оцінювання_кусково_лінійної_регресіі
{
    internal class SLRPermutation
    {
        private static List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();
        private static double elapsedTime;
        private static List<double> data_y_res = new List<double>();
        private static int _maxJoinpoints;
        private static int _gridSize;
        private static int _permutationCount = 319;
        private static double _significanceLevel = 0.025;
        private static List<double> nodes = new List<double>();
        public static double GeteLapsedTime()
        {
            return elapsedTime;
        }

        public static List<double> GetYRes()
        {
            return data_y_res;
        }

        public static void CalculatePiecewiseLinearRegression(List<double> data_x, List<double> breakpoints)
        {
            data_y_res = new List<double>();

            breakpoints = breakpoints.OrderBy(x => x).ToList();

            foreach (double x in data_x)
            {
                int segment_index = 0;
                for (int i = 1; i < breakpoints.Count; i++)
                {
                    if (x >= breakpoints[i - 1] && x <= breakpoints[i])
                    {
                        segment_index = i - 1;
                        break;
                    }
                }

                double a = coefficients[segment_index].Item1;
                double b = coefficients[segment_index].Item2;
                double y = a + b * x;

                data_y_res.Add(y);
            }
        }

        /////////////////////////
        /////////////////////////
        ///////////////////////// Сам алгоритм
        /////////////////////////
        /////////////////////////

        public static void FormingNodesList(double[] x, double[] y, int maxJoinpoints, int gridSize, double significanceLevel)
        {
            if (x.Length == 0)
                return;
            _maxJoinpoints = maxJoinpoints;
            _gridSize = gridSize;
            _permutationCount = 319;
            _significanceLevel = significanceLevel;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            int k = DetermineNumberOfJoinpoints(x, y);
            var model = FitModelWithKJoinpoints(x, y, k);
            model.ObservedValues = y;
            nodes.Clear();
            nodes = model.Joinpoints.ToList();
            nodes.Add(x[0]);
            nodes.Add(x[x.Length - 1]);
            nodes.Sort();

            coefficients.Clear();
            coefficients = FindParamSplk(x.ToList(), y.ToList(), nodes);
            stopwatch.Stop();
            elapsedTime = stopwatch.Elapsed.TotalMilliseconds;
            stopwatch.Reset();
            CalculatePiecewiseLinearRegression(x.ToList(), nodes);

        }

        public static List<double> ReduceJoinpoints(double[] x, double[] y, List<double> nodeList)
        {
            List<double> currentNodes = nodeList;
            if (currentNodes.Count <= 2) return nodeList;

            var candidateNodes = currentNodes.Skip(1).Take(currentNodes.Count - 2).ToList();
            bool changed;
            do
            {
                changed = false;

                for (int i = candidateNodes.Count - 1; i >= 0; i--)
                {
                    var tempNodes = new List<double>(currentNodes);
                    tempNodes.Remove(candidateNodes[i]);

                    var modelWithoutNode = FitModelWithFixedJoinpoints(x, y, tempNodes.Skip(1).Take(tempNodes.Count - 2).ToArray());

                    var modelWithNode = FitModelWithFixedJoinpoints(x, y, currentNodes.Skip(1).Take(currentNodes.Count - 2).ToArray());

                    double pValue = PermutationTestForNodeRemoval(x, y, modelWithoutNode, modelWithNode);

                    if (pValue > _significanceLevel)
                    {
                        currentNodes.Remove(candidateNodes[i]);
                        candidateNodes.Remove(candidateNodes[i]);
                        changed = true;
                        break;
                    }
                }
            } while (changed && currentNodes.Count > 2);
            return currentNodes;
        }

        private static double PermutationTestForNodeRemoval(double[] x, double[] y, JoinpointResult reducedModel, JoinpointResult fullModel)
        {
            var residuals = CalculateResiduals(reducedModel);

            double originalStatistic = CalculateTestStatistic(reducedModel, fullModel);

            int count = 0;
            var random = new Random();

            for (int i = 0; i < _permutationCount; i++)
            {
                var permutedResiduals = residuals.OrderBy(r => random.Next()).ToArray();

                var permutedY = fullModel.PredictedValues.Zip(permutedResiduals, (yhat, r) => yhat + r).ToArray();

                var permutedReducedModel = FitModelWithFixedJoinpoints(x, permutedY, reducedModel.Joinpoints);

                double permutedStatistic = CalculateTestStatistic(permutedReducedModel, fullModel);

                if (permutedStatistic <= originalStatistic || Math.Abs(permutedStatistic - originalStatistic) <= 1e-5) count++;
            }

            return (double)(count + 1) / (_permutationCount + 1);
        }

        private static int DetermineNumberOfJoinpoints(double[] x, double[] y)
        {
            int k = 0;

            while (k < _maxJoinpoints)
            {
                double pValue = PermutationTest(x, y, k, k + 1);
                double adjustedAlpha = _significanceLevel / (_maxJoinpoints - k);

                if (pValue > adjustedAlpha) break;
                k++;
            }

            return k;
        }

        private static double PermutationTest(double[] x, double[] y, int k0, int k1)
        {
            var nullModel = FitModelWithKJoinpoints(x, y, k0);
            var residuals = CalculateResiduals(nullModel);
            double originalStatistic = CalculateTestStatistic(
                nullModel,
                FitModelWithKJoinpoints(x, y, k1));

            int count = 0;
            var random = new Random();

            for (int i = 0; i < _permutationCount; i++)
            {
                var permutedResiduals = residuals.OrderBy(r => random.Next()).ToArray();
                var permutedY = nullModel.PredictedValues.Zip(permutedResiduals, (yhat, r) => yhat + r).ToArray();
                double permutedStatistic = CalculateTestStatistic(
                    nullModel,
                    FitModelWithKJoinpoints(x, permutedY, k1));

                if (permutedStatistic >= originalStatistic || Math.Abs(permutedStatistic - originalStatistic) <= 1e-5) count++;
            }

            return (double)(count + 1) / (_permutationCount + 1);
        }

        private static JoinpointResult FitModelWithKJoinpoints(double[] x, double[] y, int k)
        {
            if (k == 0) return FitLinearRegression(x, y);

            double minRss = double.MaxValue;
            JoinpointResult bestModel = null;

            foreach (var joinpoints in GenerateGridPoints(x, k))
            {
                var model = FitModelWithFixedJoinpoints(x, y, joinpoints);
                double rss = CalculateRss(model);

                if (rss < minRss)
                {
                    minRss = rss;
                    bestModel = model;
                }
            }

            return bestModel;
        }

        private static IEnumerable<double[]> GenerateGridPoints(double[] x, int k)
        {
            var possiblePoints = Enumerable.Range(1, x.Length - 1)
                .Where(i => i % _gridSize == 0)
                .Select(i => x[i])
                .ToList();

            return GetCombinations(possiblePoints, k);
        }

        private static IEnumerable<double[]> GetCombinations(List<double> elements, int k)
        {
            if (k == 0)
            {
                yield return new double[0];
                yield break;
            }

            for (int i = 0; i <= elements.Count - k; i++)
            {
                foreach (var next in GetCombinations(elements.Skip(i + 1).ToList(), k - 1))
                {
                    var result = new double[k];
                    result[0] = elements[i];
                    Array.Copy(next, 0, result, 1, k - 1);
                    yield return result;
                }
            }
        }

        private static JoinpointResult FitModelWithFixedJoinpoints(double[] x, double[] y, double[] joinpoints)
        {
            var designMatrix = BuildDesignMatrix(x, joinpoints);
            Vector<double> coefficients;

            coefficients = designMatrix.QR().Solve(Vector<double>.Build.Dense(y));

            var predictedValues = designMatrix * coefficients;

            return new JoinpointResult
            {
                Joinpoints = joinpoints,
                Coefficients = coefficients.ToArray(),
                PredictedValues = predictedValues.ToArray(),
                Residuals = y.Zip(predictedValues, (yi, yhat) => yi - yhat).ToArray()
            };
        }

        private static Matrix<double> BuildDesignMatrix(double[] x, double[] joinpoints)
        {
            var matrix = Matrix<double>.Build.Dense(x.Length, 2 + joinpoints.Length);

            for (int i = 0; i < x.Length; i++)
            {
                matrix[i, 0] = 1;
                matrix[i, 1] = x[i];

                for (int j = 0; j < joinpoints.Length; j++)
                {
                    matrix[i, 2 + j] = Math.Max(0, x[i] - joinpoints[j]);
                }
            }

            return matrix;
        }

        private static JoinpointResult FitLinearRegression(double[] x, double[] y)
        {
            var designMatrix = Matrix<double>.Build.DenseOfColumnArrays(
                new double[x.Length].Select(_ => 1.0).ToArray(), x);

            Vector<double> coefficients;

            coefficients = designMatrix.QR().Solve(Vector<double>.Build.Dense(y));

            var predictedValues = designMatrix * coefficients;

            return new JoinpointResult
            {
                Joinpoints = new double[0],
                Coefficients = coefficients.ToArray(),
                PredictedValues = predictedValues.ToArray(),
                Residuals = y.Zip(predictedValues, (yi, yhat) => yi - yhat).ToArray()
            };
        }

        private static double[] CalculateResiduals(JoinpointResult model)
        {
            return model.Residuals;
        }

        private static double CalculateTestStatistic(JoinpointResult nullModel, JoinpointResult altModel)
        {
            double nullRss = CalculateRss(nullModel);
            double altRss = CalculateRss(altModel);
            return nullRss / altRss;
        }

        private static double CalculateRss(JoinpointResult model)
        {
            return model.Residuals.Sum(r => r * r);
        }

        /////////////////////////
        /////////////////////////
        /////////////////////////
        /////////////////////////
        /////////////////////////

        public static List<Tuple<double, double>> GetCoefficients()
        {
            return coefficients;
        }

        public static List<double> GetNodes()
        {
            return nodes;
        }

        private static List<Tuple<double, double>> FindParamSplk(List<double> x, List<double> y, List<double> nodes)
        {
            if (x == null || y == null || x.Count != y.Count)
                throw new ArgumentException("Invalid input data: x and y must have same length");
            if (nodes == null || nodes.Count < 2)
                throw new ArgumentException("At least two nodes required");

            nodes = nodes.OrderBy(n => n).ToList();

            List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();

            for (int i = 0; i < nodes.Count - 1; i++)
            {
                double left = nodes[i];
                double right = nodes[i + 1];
                var segmentX = new List<double>();
                var segmentY = new List<double>();

                for (int j = 0; j < x.Count; j++)
                {
                    if (i == 0 && Math.Abs(x[j] - left) < double.Epsilon)
                    {
                        segmentX.Add(x[j]);
                        segmentY.Add(y[j]);
                    }
                    else if (i == nodes.Count - 2 && Math.Abs(x[j] - right) < double.Epsilon)
                    {
                        segmentX.Add(x[j]);
                        segmentY.Add(y[j]);
                    }
                    else if (x[j] > left && x[j] < right)
                    {
                        segmentX.Add(x[j]);
                        segmentY.Add(y[j]);
                    }
                    else if (i > 0 && i < nodes.Count - 2 &&
                            (Math.Abs(x[j] - left) < double.Epsilon ||
                             Math.Abs(x[j] - right) < double.Epsilon))
                    {
                        segmentX.Add(x[j]);
                        segmentY.Add(y[j]);
                    }
                }

                var regression = Fit.Line(segmentX.ToArray(), segmentY.ToArray());
                coefficients.Add(new Tuple<double, double>(regression.Item1, regression.Item2));
            }

            for (int i = 1; i < nodes.Count - 1; i++)
            {
                double node = nodes[i];
                double leftY = coefficients[i - 1].Item1 + coefficients[i - 1].Item2 * node;
                double rightY = coefficients[i].Item1 + coefficients[i].Item2 * node;

                if (Math.Abs(leftY - rightY) > 1e-6)
                {
                    coefficients[i] = new Tuple<double, double>(
                        leftY - coefficients[i].Item2 * node,
                        coefficients[i].Item2);
                }
            }

            return coefficients;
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

    public class JoinpointResult
    {
        public double[] Joinpoints { get; set; }
        public double[] Coefficients { get; set; }
        public double[] PredictedValues { get; set; }
        public double[] Residuals { get; set; }
        public double[] ObservedValues { get; set; }

        public double[] GetAPCs()
        {
            var apcs = new double[Joinpoints.Length + 1];
            double currentSlope = Coefficients[1];

            apcs[0] = 100 * (Math.Exp(currentSlope) - 1);

            for (int i = 0; i < Joinpoints.Length; i++)
            {
                currentSlope += Coefficients[2 + i];
                apcs[i + 1] = 100 * (Math.Exp(currentSlope) - 1);
            }

            return apcs;
        }
    }
}
