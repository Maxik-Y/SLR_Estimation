using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Piecewise_linear_regression_estimation
{
    internal class Data
    {
        private static readonly Random _random = new Random();
        private static List<Tuple<double, double>> data = new List<Tuple<double, double>>();

        public static List<double> GetDataX() => data.Select(p => p.Item1).ToList();
        public static List<double> GetDataY() => data.Select(p => p.Item2).ToList();

        public static bool GenerateRegressionData(
    int nodeCount,
    int totalPoints,
    double minX,
    double maxX,
    double sigma)
        {
            var (a1, bCoefficients, nodesX) = GetRegressionParametersFromUser(nodeCount);
            if (bCoefficients == null) return false;
            var aCoefficients = CalculateACoefficients(a1, bCoefficients, nodesX);

            data.Clear();
            double stepX = (maxX - minX) / (totalPoints - 1);

            for (int i = 0; i < totalPoints; i++)
            {
                double x = minX + i * stepX;
                double y = CalculatePiecewiseY(x, nodesX, aCoefficients, bCoefficients) + GenerateNoise(sigma);
                data.Add(Tuple.Create(x, y));
            }
            return true;
        }

        public static List<Tuple<double, double>> GetData()
        {
            return data;
        }

        private static (double a1, double[] bCoefficients, double[] nodesX) GetRegressionParametersFromUser(int nodeCount)
        {
            using (var form = new Form())
            using (var label = new Label())
            using (var textBox = new TextBox())
            using (var button = new Button())
            {
                form.Text = "Enter regression parameters and nodes";
                form.Width = 450;
                form.Height = 200;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterScreen;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                label.Text = $"Enter on one line separated by commas:\n" +
                            $"1) A1\n" +
                            $"2) {nodeCount + 1} coefficients B (B1, B2, ..., B{nodeCount + 1})\n" +
                            $"3) {nodeCount} nodes (v1, v2, ..., v{nodeCount})\n" +
                            $"Example for one node: (A1)2.0, (B1)0.055, (B2)-0.25, (v1)30.0\n";
                label.SetBounds(10, 0, 420, 75);
                form.Controls.Add(label);

                textBox.SetBounds(10, 70, 420, 45);
                form.Controls.Add(textBox);

                button.Text = "OK";
                button.DialogResult = DialogResult.OK;
                button.SetBounds(180, 100, 80, 25);
                form.Controls.Add(button);

                form.AcceptButton = button;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var parts = textBox.Text.Split(',')
                            .Select(p => p.Trim().Replace('.', ','))
                            .Where(p => !string.IsNullOrEmpty(p))
                            .Select(double.Parse)
                            .ToArray();

                        int totalExpectedValues = 1 + (nodeCount + 1) + nodeCount;
                        if (parts.Length != totalExpectedValues)
                            throw new ArgumentException(
                                $"Expected {totalExpectedValues} values: A1, {nodeCount + 1} coefficients B, {nodeCount} nodes");

                        double a1 = parts[0];
                        double[] bCoefficients = parts.Skip(1).Take(nodeCount + 1).ToArray();
                        double[] nodesX = parts.Skip(1 + nodeCount + 1).Take(nodeCount).ToArray();

                        for (int i = 1; i < nodesX.Length; i++)
                        {
                            if (nodesX[i] <= nodesX[i - 1])
                                throw new ArgumentException($"Nodes must be ordered: v{i} > v{i - 1}");
                        }

                        return (a1, bCoefficients, nodesX);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                return (-1.0, null, null);
            }
        }

        private static double[] CalculateACoefficients(double a1, double[] bCoefficients, double[] nodesX)
        {
            double[] aCoefficients = new double[bCoefficients.Length];
            aCoefficients[0] = a1;

            for (int j = 1; j < bCoefficients.Length; j++)
            {
                double sum = 0;
                for (int h = 0; h < j; h++)
                {
                    sum += (bCoefficients[h] - bCoefficients[h + 1]) * nodesX[h];
                }
                aCoefficients[j] = a1 + sum;
            }

            return aCoefficients;
        }

        private static double CalculatePiecewiseY(double x, double[] nodesX, double[] aCoefficients, double[] bCoefficients)
        {
            if (nodesX.Length == 0)
                return aCoefficients[0] + bCoefficients[0] * x;

            if (x <= nodesX[0])
                return aCoefficients[0] + bCoefficients[0] * x;

            for (int j = 1; j < nodesX.Length; j++)
            {
                if (x <= nodesX[j])
                    return aCoefficients[j] + bCoefficients[j] * x;
            }

            return aCoefficients[nodesX.Length] + bCoefficients[nodesX.Length] * x;
        }

        private static double GenerateNoise(double sigma)
        {
            double u1 = 1.0 - _random.NextDouble();
            double u2 = 1.0 - _random.NextDouble();
            double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
            return sigma * randStdNormal;
        }

        public static bool LoadDataFromFile()
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Data files (*.csv; *.txt; *.dat)|*.csv;*.txt;*.dat|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = openFileDialog.FileName;
                        string[] lines = File.ReadAllLines(filePath);
                        data.Clear();
                        foreach (string line in lines)
                        {
                            if (string.IsNullOrWhiteSpace(line))
                                continue;

                            string[] parts = Regex.Split(line, @"[; : | \t]+");
                            if (parts.Length >= 2)
                            {
                                if (double.TryParse(parts[0].Replace('.', ','), out double x) &&
                                    double.TryParse(parts[1].Replace('.', ','), out double y))
                                {
                                    data.Add(Tuple.Create(x, y));
                                }
                            }
                        }
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}",
                                      "Error",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Error);
                        return false;
                    }
                }
                return false;
            }
        }
    }
}
