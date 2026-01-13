using iTextSharp.text.pdf;
using iTextSharp.text;
using Permutation_Test_Experiment;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Оцінювання_кусково_лінійної_регресіі;
using static iTextSharp.text.pdf.events.IndexEvents;
using System.Diagnostics;

namespace Piecewise_linear_regression_estimation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel4.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            panel2.Enabled = false;
            button4.Enabled = false;
            comboBoxAlgCT1.SelectedIndex = 0;
            comboBoxAlgCT2.SelectedIndex = 0;
            comboBoxAlgCT3.SelectedIndex = 0;
            comboBoxAlgCT4.SelectedIndex = 0;
            algorithmsNumber.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Series series = new Series();
            List<double> data_y_res = new List<double>();
            List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();
            double r2 = -1;
            double rmse = -1;
            List<double> lowerBounds = new List<double>();
            List<double> upperBounds = new List<double>();
            List<int> node = new List<int>();
            var data_x = Data.GetDataX();
            var data_y = Data.GetDataY();
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    panel4.Visible = false;
                    panel5.Visible = false;
                    panel6.Visible = true;
                    SLRAuto.SetData(Data.GetDataX(), Data.GetDataY(), (int)numericQLength.Value);
                    chart1.Series["MySLR"].Points.Clear();
                    chart1.Series["SLRThorough"].Points.Clear();
                    chart1.Series["SLRFast"].Points.Clear();
                    chart1.Series["PermutationSLR"].Points.Clear();
                    chart1.Series["LinearRegression"].Points.Clear();
                    chart1.Series["ONLR"].Points.Clear();

                    chart1.Series["MySLR"].Enabled = true;
                    chart1.Series["SLRThorough"].Enabled = false;
                    chart1.Series["SLRFast"].Enabled = false;
                    chart1.Series["PermutationSLR"].Enabled = false;
                    chart1.Series["LinearRegression"].Enabled = false;
                    chart1.Series["ONLR"].Enabled = false;
                    series = chart1.Series["MySLR"];
                    data_y_res = SLRAuto.GetYRes();
                    for (int i = 0; i < data_x.Count; i++)
                    {
                        series.Points.AddXY(data_x[i], data_y_res[i]);
                    }
                    dataGridView2.Rows.Clear();
                    coefficients = SLRAuto.GetCoefficients();
                    node = SLRAuto.GetNodes();
                    for (int i = 0; i < coefficients.Count; i++)
                    {
                        dataGridView2.Rows.Add(i + 1, coefficients[i].Item1, coefficients[i].Item2, Data.GetDataX()[node[i + 1]]);
                    }
                    dataGridView3.Rows.Clear();
                    if (Data.GetDataX().Count != 0)
                    {
                        (r2, rmse) = SLRAuto.EvaluateModel(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        dataGridView3.Rows.Add("R^2", r2);
                        dataGridView3.Rows.Add("RMSE", rmse);


                        (lowerBounds, upperBounds) = SLRAuto.GetConfidenceBands(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        chart1.Series["LowerBounds"].Points.Clear();
                        series = chart1.Series["LowerBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < lowerBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], lowerBounds[i]);
                        }
                        chart1.Series["UpperBounds"].Points.Clear();
                        series = chart1.Series["UpperBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < upperBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], upperBounds[i]);
                        }

                        textBox1.Text = Convert.ToString(SLRAuto.GeteLapsedTime());
                    }
                    break;
                case 1:
                    label6.Visible = false;
                    numericHalfLength.Visible = false;
                    panel4.Visible = true;
                    panel5.Visible = false;
                    panel6.Visible = false;
                    SLRThorough.SegmentedRegressionThorough(Data.GetDataX(), Data.GetDataY(), (double)numericTolerance.Value);
                    chart1.Series["MySLR"].Points.Clear();
                    chart1.Series["SLRThorough"].Points.Clear();
                    chart1.Series["SLRFast"].Points.Clear();
                    chart1.Series["PermutationSLR"].Points.Clear();
                    chart1.Series["LinearRegression"].Points.Clear();
                    chart1.Series["ONLR"].Points.Clear();

                    chart1.Series["SLRThorough"].Enabled = true;
                    chart1.Series["MySLR"].Enabled = false;
                    chart1.Series["SLRFast"].Enabled = false;
                    chart1.Series["PermutationSLR"].Enabled = false;
                    chart1.Series["LinearRegression"].Enabled = false;
                    chart1.Series["ONLR"].Enabled = false;
                    series = chart1.Series["SLRThorough"];
                    data_y_res = SLRThorough.GetYRes();
                    for (int i = 0; i < data_x.Count; i++)
                    {
                        series.Points.AddXY(data_x[i], data_y_res[i]);
                    }
                    dataGridView2.Rows.Clear();
                    coefficients = SLRThorough.GetCoefficients();
                    node = SLRThorough.GetNodes();
                    for (int i = 0; i < coefficients.Count; i++)
                    {
                        dataGridView2.Rows.Add(i + 1, coefficients[i].Item1, coefficients[i].Item2, Data.GetDataX()[node[i + 1]]);
                    }
                    dataGridView3.Rows.Clear();
                    if (Data.GetDataX().Count != 0)
                    {
                        (r2, rmse) = SLRThorough.EvaluateModel(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        dataGridView3.Rows.Add("R^2", r2);
                        dataGridView3.Rows.Add("RMSE", rmse);

                        (lowerBounds, upperBounds) = SLRThorough.GetConfidenceBands(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        chart1.Series["LowerBounds"].Points.Clear();
                        series = chart1.Series["LowerBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < lowerBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], lowerBounds[i]);
                        }
                        chart1.Series["UpperBounds"].Points.Clear();
                        series = chart1.Series["UpperBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < upperBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], upperBounds[i]);
                        }

                        textBox1.Text = Convert.ToString(SLRThorough.GeteLapsedTime());
                    }
                    break;
                case 2:
                    label6.Visible = true;
                    numericHalfLength.Visible = true;
                    panel4.Visible = true;
                    panel5.Visible = false;
                    panel6.Visible = false;
                    SLRFast.SegmentedRegressionFast(Data.GetDataX(), Data.GetDataY(), (double)numericTolerance.Value, (int)numericHalfLength.Value);
                    chart1.Series["MySLR"].Points.Clear();
                    chart1.Series["SLRThorough"].Points.Clear();
                    chart1.Series["SLRFast"].Points.Clear();
                    chart1.Series["PermutationSLR"].Points.Clear();
                    chart1.Series["LinearRegression"].Points.Clear();
                    chart1.Series["ONLR"].Points.Clear();

                    chart1.Series["SLRFast"].Enabled = true;
                    chart1.Series["MySLR"].Enabled = false;
                    chart1.Series["SLRThorough"].Enabled = false;
                    chart1.Series["PermutationSLR"].Enabled = false;
                    chart1.Series["LinearRegression"].Enabled = false;
                    chart1.Series["ONLR"].Enabled = false;
                    series = chart1.Series["SLRFast"];
                    data_y_res = SLRFast.GetYRes();
                    for (int i = 0; i < data_x.Count; i++)
                    {
                        series.Points.AddXY(data_x[i], data_y_res[i]);
                    }
                    dataGridView2.Rows.Clear();
                    coefficients = SLRFast.GetCoefficients();
                    node = SLRFast.GetNodes();
                    for (int i = 0; i < coefficients.Count; i++)
                    {
                        dataGridView2.Rows.Add(i + 1, coefficients[i].Item1, coefficients[i].Item2, Data.GetDataX()[node[i + 1]]);
                    }
                    dataGridView3.Rows.Clear();
                    if (Data.GetDataX().Count != 0)
                    {
                        (r2, rmse) = SLRFast.EvaluateModel(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        dataGridView3.Rows.Add("R^2", r2);
                        dataGridView3.Rows.Add("RMSE", rmse);

                        (lowerBounds, upperBounds) = SLRFast.GetConfidenceBands(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        chart1.Series["LowerBounds"].Points.Clear();
                        series = chart1.Series["LowerBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < lowerBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], lowerBounds[i]);
                        }
                        chart1.Series["UpperBounds"].Points.Clear();
                        series = chart1.Series["UpperBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < upperBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], upperBounds[i]);
                        }

                        textBox1.Text = Convert.ToString(SLRFast.GeteLapsedTime());
                    }
                    break;
                case 3:
                    panel4.Visible = false;
                    panel5.Visible = true;
                    panel6.Visible = false;
                    SLRPermutation.FormingNodesList(Data.GetDataX().ToArray(), Data.GetDataY().ToArray(), (int)numericMaxNodes.Value, (int)numericGridSize.Value, (double)numericSignLevel.Value);
                    chart1.Series["MySLR"].Points.Clear();
                    chart1.Series["SLRThorough"].Points.Clear();
                    chart1.Series["SLRFast"].Points.Clear();
                    chart1.Series["PermutationSLR"].Points.Clear();
                    chart1.Series["LinearRegression"].Points.Clear();
                    chart1.Series["ONLR"].Points.Clear();

                    chart1.Series["PermutationSLR"].Enabled = true;
                    chart1.Series["MySLR"].Enabled = false;
                    chart1.Series["SLRThorough"].Enabled = false;
                    chart1.Series["SLRFast"].Enabled = false;
                    chart1.Series["LinearRegression"].Enabled = false;
                    chart1.Series["ONLR"].Enabled = false;
                    series = chart1.Series["PermutationSLR"];
                    data_y_res = SLRPermutation.GetYRes();
                    for (int i = 0; i < data_x.Count; i++)
                    {
                        series.Points.AddXY(data_x[i], data_y_res[i]);
                    }
                    dataGridView2.Rows.Clear();
                    coefficients = SLRPermutation.GetCoefficients();
                    var nodes = SLRPermutation.GetNodes();
                    for (int i = 0; i < coefficients.Count; i++)
                    {
                        dataGridView2.Rows.Add(i + 1, coefficients[i].Item1, coefficients[i].Item2, nodes[i + 1]);
                    }
                    dataGridView3.Rows.Clear();
                    if (Data.GetDataX().Count != 0)
                    {
                        (r2, rmse) = SLRPermutation.EvaluateModel(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        dataGridView3.Rows.Add("R^2", r2);
                        dataGridView3.Rows.Add("RMSE", rmse);

                        (lowerBounds, upperBounds) = SLRPermutation.GetConfidenceBands(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        chart1.Series["LowerBounds"].Points.Clear();
                        series = chart1.Series["LowerBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < lowerBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], lowerBounds[i]);
                        }
                        chart1.Series["UpperBounds"].Points.Clear();
                        series = chart1.Series["UpperBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < upperBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], upperBounds[i]);
                        }

                        textBox1.Text = Convert.ToString(SLRPermutation.GeteLapsedTime());
                    }
                    break;
                case 4:
                    panel4.Visible = false;
                    panel5.Visible = false;
                    panel6.Visible = false;
                    LinearRegression.LoadData(Data.GetDataX(), Data.GetDataY());
                    chart1.Series["MySLR"].Points.Clear();
                    chart1.Series["SLRThorough"].Points.Clear();
                    chart1.Series["SLRFast"].Points.Clear();
                    chart1.Series["PermutationSLR"].Points.Clear();
                    chart1.Series["LinearRegression"].Points.Clear();
                    chart1.Series["ONLR"].Points.Clear();

                    chart1.Series["MySLR"].Enabled = false;
                    chart1.Series["SLRThorough"].Enabled = false;
                    chart1.Series["SLRFast"].Enabled = false;
                    chart1.Series["PermutationSLR"].Enabled = false;
                    chart1.Series["LinearRegression"].Enabled = true;
                    chart1.Series["ONLR"].Enabled = false;
                    series = chart1.Series["LinearRegression"];
                    data_y_res = LinearRegression.GetYRes();
                    for (int i = 0; i < data_x.Count; i++)
                    {
                        series.Points.AddXY(data_x[i], data_y_res[i]);
                    }
                    dataGridView2.Rows.Clear();
                    var coefficient = LinearRegression.GetCoefficients();

                    dataGridView3.Rows.Clear();
                    if (Data.GetDataX().Count != 0)
                    {
                        dataGridView2.Rows.Add(1, coefficient.Item1, coefficient.Item2, Data.GetDataX()[Data.GetDataX().Count - 1]);
                        (r2, rmse) = LinearRegression.EvaluateModel(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        dataGridView3.Rows.Add("R^2", r2);
                        dataGridView3.Rows.Add("RMSE", rmse);


                        (lowerBounds, upperBounds) = LinearRegression.GetConfidenceBands(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        chart1.Series["LowerBounds"].Points.Clear();
                        series = chart1.Series["LowerBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < lowerBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], lowerBounds[i]);
                        }
                        chart1.Series["UpperBounds"].Points.Clear();
                        series = chart1.Series["UpperBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < upperBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], upperBounds[i]);
                        }

                        textBox1.Text = Convert.ToString(LinearRegression.GeteLapsedTime());
                    }
                    break;

                case 5:
                    panel4.Visible = false;
                    panel5.Visible = false;
                    panel6.Visible = true;
                    ONLR.LoadData(Data.GetDataX(), Data.GetDataY(), (int)numericQLength.Value);
                    chart1.Series["MySLR"].Points.Clear();
                    chart1.Series["SLRThorough"].Points.Clear();
                    chart1.Series["SLRFast"].Points.Clear();
                    chart1.Series["PermutationSLR"].Points.Clear();
                    chart1.Series["LinearRegression"].Points.Clear();
                    chart1.Series["ONLR"].Points.Clear();

                    chart1.Series["MySLR"].Enabled = false;
                    chart1.Series["SLRThorough"].Enabled = false;
                    chart1.Series["SLRFast"].Enabled = false;
                    chart1.Series["PermutationSLR"].Enabled = false;
                    chart1.Series["LinearRegression"].Enabled = false;
                    chart1.Series["ONLR"].Enabled = true;
                    series = chart1.Series["ONLR"];
                    data_y_res = ONLR.GetYRes();
                    for (int i = 0; i < data_x.Count; i++)
                    {
                        series.Points.AddXY(data_x[i], data_y_res[i]);
                    }
                    dataGridView2.Rows.Clear();
                    coefficients = ONLR.GetCoefficients();
                    node = ONLR.GetNodes();
                    for (int i = 0; i < coefficients.Count; i++)
                    {
                        dataGridView2.Rows.Add(i + 1, coefficients[i].Item1, coefficients[i].Item2, Data.GetDataX()[node[i + 1]]);
                    }
                    dataGridView3.Rows.Clear();
                    if (Data.GetDataX().Count != 0)
                    {
                        (r2, rmse) = ONLR.EvaluateModel(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        dataGridView3.Rows.Add("R^2", r2);
                        dataGridView3.Rows.Add("RMSE", rmse);


                        (lowerBounds, upperBounds) = ONLR.GetConfidenceBands(Data.GetDataX().ToArray(), Data.GetDataY().ToArray());
                        chart1.Series["LowerBounds"].Points.Clear();
                        series = chart1.Series["LowerBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < lowerBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], lowerBounds[i]);
                        }
                        chart1.Series["UpperBounds"].Points.Clear();
                        series = chart1.Series["UpperBounds"];
                        series.Color = Color.Red;
                        for (int i = 0; i < upperBounds.Count; i++)
                        {
                            series.Points.AddXY(data_x[i], upperBounds[i]);
                        }

                        textBox1.Text = Convert.ToString(ONLR.GeteLapsedTime());
                    }
                    break;
            }
            if (lowerBounds.Count != 0)
            {
                chart1.ChartAreas[0].AxisY.Minimum = lowerBounds.Min();
                chart1.ChartAreas[0].AxisY.Maximum = upperBounds.Max();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool permission = false;
            textBox1.Text = "";
            if (!radioButton1.Checked)
            {
                int nodeCount = (int)numericNodesAmount.Value;
                int totalPoints = (int)numericPointsAmount.Value;
                double min_x = (double)numericXMin.Value;
                double max_x = (double)numericXMax.Value;
                double sigma = (double)numericSigma.Value;
                permission = Data.GenerateRegressionData(nodeCount, totalPoints, min_x, max_x, sigma);
            }
            else
            {
                permission = Data.LoadDataFromFile();
            }
            if (permission)
            {
                chart1.Series["InputData"].Points.Clear();
                Series series = chart1.Series["InputData"];
                var data_x = Data.GetDataX();
                var data_y = Data.GetDataY();
                for (int i = 0; i < data_x.Count; i++)
                {
                    series.Points.AddXY(data_x[i], data_y[i]);
                }
                dataGridView1.Rows.Clear();
                for (int i = 0; i < data_x.Count; i++)
                {
                    dataGridView1.Rows.Add(i + 1, data_x[i], data_y[i]);
                }
                comboBox1_SelectedIndexChanged(sender, e);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                panel2.Enabled = false;
                button4.Enabled = false;
            }
            else
            {
                panel2.Enabled = true;
                button4.Enabled = true;
            }
        }

        private void numericQLength_ValueChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void numericSignLevel_ValueChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void numericMaxNodes_ValueChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void numericTolerance_ValueChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void numericHalfLength_ValueChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void numericMinSegm_ValueChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView4.Columns.Clear();
            dataGridView4.Rows.Clear();

            PrintResult(0.04, 0, "0-1");
            PrintResult(0.02, 0, "0-2");
            PrintResult(0.06, 1, "1-1");
            PrintResult(0.03, 1, "1-2");
            PrintResult(0.015, 1, "1-3");
            PrintResult(0.054, 2, "2-1");
            PrintResult(0.029, 2, "2-2");

            PrintResult(0.0145, 2, "2-3");

            PrintResult(0.02, 3, "3-1");
            PrintResult(0.01, 3, "3-2");

            PrintResult(0.005, 3, "3-3");

            PrintResult(0.023, 4, "4-1");

            PrintResult(0.0115, 4, "4-2");
            PrintResult(0.024, 5, "5-1");

            PrintResult(0.012, 5, "5-2");
            PrintResult(0.006, 5, "5-3");
            PrintResult(0.034, 6, "6-1");
            PrintResult(0.017, 6, "6-2");
            PrintResult(0.0085, 6, "6-3");

            for (int i = 0; i < dataGridView4.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView4.Columns.Count; j++)
                {
                    if (dataGridView4.Rows[i].Cells[j].Value == null)
                        dataGridView4.Rows[i].Cells[j].Value = 0;
                }
            }
        }

        void PrintResult(double sigma, int variant, string caseName)
        {
            ExpData exp_data = new ExpData();
            Dictionary<int, int> changePointCounts = new Dictionary<int, int>();
            for (int i = 0; i < (int)numericExpAmount.Value; i++)
            {
                exp_data.generateData((int)numericPointsAmountExp.Value, (double)numericXMinExp.Value, (double)numericXMaxExp.Value, sigma, variant);
                int count = 0;
                switch (comboBox2.SelectedIndex)
                {
                    case 0:
                        SLRAuto.SetData(exp_data.getX(), exp_data.getY(), (int)numericQLengthExp.Value);
                        count = SLRAuto.GetNodes().Count - 2;
                        break;

                    case 1:
                        SLRThorough.SegmentedRegressionThorough(exp_data.getX(), exp_data.getY(), (double)numericToleranceExp.Value);
                        count = SLRThorough.GetNodes().Count - 2;
                        break;

                    case 2:
                        SLRFast.SegmentedRegressionFast(exp_data.getX(), exp_data.getY(), (double)numericToleranceExp.Value, (int)numericHalfLengthExp.Value);
                        count = SLRFast.GetNodes().Count - 2;
                        break;

                    case 3:
                        SLRPermutation.FormingNodesList(exp_data.getX().ToArray(), exp_data.getY().ToArray(), (int)numericMaxNodesExp.Value, (int)numericGridSizeExp.Value, (double)numericSignLevelExp.Value);
                        count = SLRPermutation.GetNodes().Count - 2;
                        break;
                }

                if (changePointCounts.ContainsKey(count))
                {
                    changePointCounts[count]++;
                }
                else
                {
                    changePointCounts[count] = 1;
                }
            }

            var sortedDict = changePointCounts
                .OrderBy(pair => pair.Key)
                .ToDictionary(pair => pair.Key, pair => pair.Value);

            if (sortedDict.Keys.Max() >= dataGridView4.ColumnCount)
            {
                for (int i = dataGridView4.ColumnCount; i <= sortedDict.Keys.Max(); i++)
                {
                    dataGridView4.Columns.Add($"Column{i}", $"{i}");
                }
            }
            dataGridView4.Rows.Add();
            dataGridView4.Rows[dataGridView4.Rows.Count - 1].HeaderCell.Value = caseName;
            foreach (var entry in sortedDict)
            {
                dataGridView4.Rows[dataGridView4.Rows.Count - 1].Cells[entry.Key].Value = entry.Value / (double)numericExpAmount.Value;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox2.SelectedIndex)
            {
                case 0:
                    panel9.Visible = false;
                    panel11.Visible = false;
                    panel10.Visible = true;
                    break;
                case 1:
                    label17.Visible = false;
                    numericHalfLengthExp.Visible = false;
                    panel9.Visible = true;
                    panel10.Visible = false;
                    panel11.Visible = false;
                    break;
                case 2:
                    label17.Visible = true;
                    numericHalfLengthExp.Visible = true;
                    panel9.Visible = true;
                    panel10.Visible = false;
                    panel11.Visible = false;
                    break;
                case 3:
                    panel10.Visible = false;
                    panel11.Visible = true;
                    panel9.Visible = false;
                    break;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView4.Rows.Count == 0) return;

            Document doc = new Document(PageSize.A4.Rotate(), 10, 10, 10, 10);
            PdfWriter.GetInstance(doc, new FileStream($"{comboBox2.Text}_experiment_results.pdf", FileMode.Create));
            doc.Open();

            PdfPTable pdfTable = new PdfPTable(dataGridView4.ColumnCount + 1);
            pdfTable.WidthPercentage = 100;

            var headerFont = FontFactory.GetFont("Arial", 12);
            var cellFont = FontFactory.GetFont("Arial", 12);
            var headerBackground = new BaseColor(230, 230, 230);

            PdfPCell rowHeaderCell = new PdfPCell(new Phrase("№", headerFont));
            rowHeaderCell.BackgroundColor = headerBackground;
            pdfTable.AddCell(rowHeaderCell);

            foreach (DataGridViewColumn column in dataGridView4.Columns)
            {
                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, headerFont));
                cell.BackgroundColor = headerBackground;
                pdfTable.AddCell(cell);
            }

            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                if (row.IsNewRow) continue;

                string rowHeader = row.HeaderCell.Value?.ToString() ?? row.Index.ToString();
                PdfPCell indexCell = new PdfPCell(new Phrase(rowHeader, cellFont));
                indexCell.BackgroundColor = headerBackground;
                pdfTable.AddCell(indexCell);

                foreach (DataGridViewCell cell in row.Cells)
                {
                    pdfTable.AddCell(new Phrase(cell.Value?.ToString() ?? "", cellFont));
                }
            }

            doc.Add(pdfTable);
            doc.Close();
            MessageBox.Show($"Results saved to file {comboBox2.Text}_experiment_results.pdf!");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var data = Data.GetData();
            if (data.Count != 0)
            {
                using (var saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    saveFileDialog.Title = "Save regression data";
                    saveFileDialog.DefaultExt = "txt";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            var fileContent = new StringBuilder();
                            foreach (var point in data)
                            {
                                fileContent.AppendLine($"{point.Item1}  {point.Item2}");
                            }

                            File.WriteAllText(saveFileDialog.FileName, fileContent.ToString().Replace(',', '.'));

                            MessageBox.Show("Data saved successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error saving file: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int algorithms_number = Convert.ToInt32(algorithmsNumber.SelectedItem);

            dataGridView5.Columns.Clear();

            for (int i = 0; i < algorithms_number; i++)
            {
                string columnName = "col" + (i + 1);
                string headerText = (i + 1) + " Alg Acc (%)";
                dataGridView5.Columns.Add(columnName, headerText);
            }

            for (int i = 0; i < algorithms_number; i++)
            {
                string columnName = "col" + (algorithms_number + i + 1);
                string headerText = (i + 1) + " Alg Avrg Run Time (ms)";
                dataGridView5.Columns.Add(columnName, headerText);
            }

            ExecuteCT(0.04, 0, "0-1", 0, algorithms_number);
            ExecuteCT(0.02, 0, "0-2", 0, algorithms_number);
            ExecuteCT(0.06, 1, "1-1", 1, algorithms_number);
            ExecuteCT(0.03, 1, "1-2", 1, algorithms_number);

            ExecuteCT(0.015, 1, "1-3", 1, algorithms_number);
            ExecuteCT(0.054, 2, "2-1", 1, algorithms_number);



            ExecuteCT(0.029, 2, "2-2", 1, algorithms_number);
            ExecuteCT(0.0145, 2, "2-3", 1, algorithms_number);
            ExecuteCT(0.02, 3, "3-1", 2, algorithms_number);
            ExecuteCT(0.01, 3, "3-2", 2, algorithms_number);

            ExecuteCT(0.005, 3, "3-3", 2, algorithms_number);
            ExecuteCT(0.023, 4, "4-1", 2, algorithms_number);
            ExecuteCT(0.0115, 4, "4-2", 2, algorithms_number);

            ExecuteCT(0.024, 5, "5-1", 3, algorithms_number);
            ExecuteCT(0.012, 5, "5-2", 3, algorithms_number);
            ExecuteCT(0.006, 5, "5-3", 3, algorithms_number);
            ExecuteCT(0.034, 6, "6-1", 3, algorithms_number);
            ExecuteCT(0.017, 6, "6-2", 3, algorithms_number);
            ExecuteCT(0.0085, 6, "6-3", 3, algorithms_number);
        }

        void ExecuteCT(double sigma, int variant, string caseName, int nodeCount, int algorithms_number)
        {
            dataGridView5.Rows.Add();
            for (int i = 0; i < algorithms_number; i++)
            {
                PrintResultCT(sigma, variant, caseName, nodeCount, i, algorithms_number);
            }
        }

        void PrintResultCT(double sigma, int variant, string caseName, int nodeCount, int alg, int algorithms_number)
        {
            ExpData exp_data = new ExpData();
            int count = 0;
            int true_tests = 0;
            Stopwatch stopwatch = new Stopwatch();
            int q_length = 0;
            double tolerance = 0.0;
            int half_length = 0;
            int max_nodes = 0;
            int grid_size = 0;
            double sign_level = 0.0;
            int selected_alg = 0;
            switch (alg)
            {
                case 0:
                    selected_alg = comboBoxAlgCT1.SelectedIndex;
                    q_length = (int)numericQLengthCT1.Value;
                    tolerance = (double)numericToleranceCT1.Value;
                    half_length = (int)numericHalfLengthCT1.Value;
                    max_nodes = (int)numericMaxNodesCT1.Value;
                    grid_size = (int)numericGridSizeCT1.Value;
                    sign_level = (double)numericSignLevelCT1.Value;
                    break;

                case 1:
                    selected_alg = comboBoxAlgCT2.SelectedIndex;
                    q_length = (int)numericQLengthCT2.Value;
                    tolerance = (double)numericToleranceCT2.Value;
                    half_length = (int)numericHalfLengthCT2.Value;
                    max_nodes = (int)numericMaxNodesCT2.Value;
                    grid_size = (int)numericGridSizeCT2.Value;
                    sign_level = (double)numericSignLevelCT2.Value;
                    break;

                case 2:
                    selected_alg = comboBoxAlgCT3.SelectedIndex;
                    q_length = (int)numericQLengthCT3.Value;
                    tolerance = (double)numericToleranceCT3.Value;
                    half_length = (int)numericHalfLengthCT3.Value;
                    max_nodes = (int)numericMaxNodesCT3.Value;
                    grid_size = (int)numericGridSizeCT3.Value;
                    sign_level = (double)numericSignLevelCT3.Value;
                    break;

                case 3:
                    selected_alg = comboBoxAlgCT4.SelectedIndex;
                    q_length = (int)numericQLengthCT4.Value;
                    tolerance = (double)numericToleranceCT4.Value;
                    half_length = (int)numericHalfLengthCT4.Value;
                    max_nodes = (int)numericMaxNodesCT4.Value;
                    grid_size = (int)numericGridSizeCT4.Value;
                    sign_level = (double)numericSignLevelCT4.Value;
                    break;
            }
            for (int i = 0; i < (int)numericCTAmount.Value; i++)
            {
                exp_data.generateData((int)numericPointsAmountCT.Value, (double)numericXMinCT.Value, (double)numericXMaxCT.Value, sigma, variant);
                stopwatch.Start();
                switch (selected_alg)
                {
                    case 0:
                        SLRAuto.SetData(exp_data.getX(), exp_data.getY(), q_length);
                        count = SLRAuto.GetNodes().Count - 2;
                        break;

                    case 1:
                        SLRThorough.SegmentedRegressionThorough(exp_data.getX(), exp_data.getY(), tolerance);
                        count = SLRThorough.GetNodes().Count - 2;
                        break;

                    case 2:
                        SLRFast.SegmentedRegressionFast(exp_data.getX(), exp_data.getY(), tolerance, half_length);
                        count = SLRFast.GetNodes().Count - 2;
                        break;

                    case 3:
                        SLRPermutation.FormingNodesList(exp_data.getX().ToArray(), exp_data.getY().ToArray(), max_nodes, grid_size, sign_level);
                        count = SLRPermutation.GetNodes().Count - 2;
                        break;
                }
                stopwatch.Stop();
                if (nodeCount == count)
                {
                    true_tests++;
                }
            }

            dataGridView5.Rows[dataGridView5.Rows.Count - 1].HeaderCell.Value = caseName;
            dataGridView5.Rows[dataGridView5.Rows.Count - 1].Cells[alg].Value = true_tests / (double)numericCTAmount.Value * 100.0;
            dataGridView5.Rows[dataGridView5.Rows.Count - 1].Cells[algorithms_number + alg].Value = stopwatch.Elapsed.TotalMilliseconds / (double)numericCTAmount.Value;
        }

        private void comboBoxAlgCT1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxAlgCT1.SelectedIndex)
            {
                case 0:
                    panel15.Visible = true;
                    panel16.Visible = false;
                    panel14.Visible = false;
                    break;
                case 1:
                    label31.Visible = false;
                    numericHalfLengthCT1.Visible = false;
                    panel16.Visible = true;
                    panel15.Visible = false;
                    panel14.Visible = false;
                    break;
                case 2:
                    label31.Visible = true;
                    numericHalfLengthCT1.Visible = true;
                    panel16.Visible = true;
                    panel15.Visible = false;
                    panel14.Visible = false;
                    break;
                case 3:
                    panel16.Visible = false;
                    panel15.Visible = false;
                    panel14.Visible = true;
                    break;
            }
        }

        private void comboBoxAlgCT2_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxAlgCT2.SelectedIndex)
            {
                case 0:
                    panel19.Visible = true;
                    panel20.Visible = false;
                    panel18.Visible = false;
                    break;
                case 1:
                    label37.Visible = false;
                    numericHalfLengthCT2.Visible = false;
                    panel20.Visible = true;
                    panel19.Visible = false;
                    panel18.Visible = false;
                    break;
                case 2:
                    label37.Visible = true;
                    numericHalfLengthCT2.Visible = true;
                    panel20.Visible = true;
                    panel19.Visible = false;
                    panel18.Visible = false;
                    break;
                case 3:
                    panel20.Visible = false;
                    panel19.Visible = false;
                    panel18.Visible = true;
                    break;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView5.Rows.Count == 0) return;

            Document doc = new Document(PageSize.A4.Rotate(), 10, 10, 10, 10);
            PdfWriter.GetInstance(doc, new FileStream($"{comboBoxAlgCT1.Text}-{comboBoxAlgCT2.Text}_comparative_test_results.pdf", FileMode.Create));
            doc.Open();

            PdfPTable pdfTable = new PdfPTable(dataGridView5.ColumnCount + 1);
            pdfTable.WidthPercentage = 100;

            var headerFont = FontFactory.GetFont("Arial", 12);
            var cellFont = FontFactory.GetFont("Arial", 12);
            var headerBackground = new BaseColor(230, 230, 230);

            PdfPCell rowHeaderCell = new PdfPCell(new Phrase("№", headerFont));
            rowHeaderCell.BackgroundColor = headerBackground;
            pdfTable.AddCell(rowHeaderCell);

            foreach (DataGridViewColumn column in dataGridView5.Columns)
            {
                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, headerFont));
                cell.BackgroundColor = headerBackground;
                pdfTable.AddCell(cell);
            }

            foreach (DataGridViewRow row in dataGridView5.Rows)
            {
                if (row.IsNewRow) continue;

                string rowHeader = row.HeaderCell.Value?.ToString() ?? row.Index.ToString();
                PdfPCell indexCell = new PdfPCell(new Phrase(rowHeader, cellFont));
                indexCell.BackgroundColor = headerBackground;
                pdfTable.AddCell(indexCell);

                foreach (DataGridViewCell cell in row.Cells)
                {
                    pdfTable.AddCell(new Phrase(cell.Value?.ToString() ?? "", cellFont));
                }
            }

            doc.Add(pdfTable);
            doc.Close();
            MessageBox.Show($"Results saved to file {comboBox2.Text}_experiment_results.pdf!");
        }

        private void comboBoxAlgCT3_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxAlgCT3.SelectedIndex)
            {
                case 0:
                    panel24.Visible = true;
                    panel25.Visible = false;
                    panel26.Visible = false;
                    break;
                case 1:
                    label43.Visible = false;
                    numericHalfLengthCT3.Visible = false;
                    panel25.Visible = true;
                    panel24.Visible = false;
                    panel26.Visible = false;
                    break;
                case 2:
                    label43.Visible = true;
                    numericHalfLengthCT3.Visible = true;
                    panel25.Visible = true;
                    panel24.Visible = false;
                    panel26.Visible = false;
                    break;
                case 3:
                    panel24.Visible = false;
                    panel25.Visible = false;
                    panel26.Visible = true;
                    break;
            }
        }

        private void comboBoxAlgCT4_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxAlgCT4.SelectedIndex)
            {
                case 0:
                    panel28.Visible = true;
                    panel29.Visible = false;
                    panel30.Visible = false;
                    break;
                case 1:
                    label50.Visible = false;
                    numericHalfLengthCT4.Visible = false;
                    panel29.Visible = true;
                    panel28.Visible = false;
                    panel30.Visible = false;
                    break;
                case 2:
                    label50.Visible = true;
                    numericHalfLengthCT4.Visible = true;
                    panel29.Visible = true;
                    panel28.Visible = false;
                    panel30.Visible = false;
                    break;
                case 3:
                    panel28.Visible = false;
                    panel29.Visible = false;
                    panel30.Visible = true;
                    break;
            }
        }

        private void algorithmsNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (algorithmsNumber.SelectedIndex)
            {
                case 0:
                    panel23.Visible = false;
                    panel27.Visible = false;
                    label39.Visible = false;
                    label48.Visible = false;
                    break;
                case 1:
                    panel23.Visible = true;
                    panel27.Visible = false;
                    label39.Visible = true;
                    label48.Visible = false;
                    break;
                case 2:
                    panel23.Visible = true;
                    panel27.Visible = true;
                    label39.Visible = true;
                    label48.Visible = true;
                    break;
            }
        }
    }
}
