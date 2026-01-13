using MathNet.Numerics.Distributions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Piecewise_linear_regression_estimation
{
    internal class ExpData
    {
        private List<double> data_x;
        private List<double> data_y;

        public ExpData()
        {
            data_x = new List<double>();
            data_y = new List<double>();
        }

        public ExpData(List<double> _x, List<double> _y)
        {
            data_x = _x.ToList();
            data_y = _y.ToList();
        }

        public void generateData(int numberOfPoints, double minX, double maxX, double sigma, int variant)
        {
            Dictionary<double, double> points = new Dictionary<double, double>();
            Random random = new Random();

            double stepX = (maxX - minX) / (numberOfPoints - 1);

            for (int i = 0; i < numberOfPoints; i++)
            {
                double x = i * stepX + minX;

                double y = modelFunction(x, variant);

                double noise = generateNormalNoise(random, 0.0, sigma);

                double noisyY = y + noise;

                points.Add(x, noisyY);
            }
            var sortedPoints = points.OrderBy(point => point.Key).ToDictionary(pair => pair.Key, pair => pair.Value);
            data_x.Clear();
            data_y.Clear();
            foreach (var elem in sortedPoints)
            {
                data_x.Add(elem.Key);
                data_y.Add(elem.Value);
            }
        }

        public List<double> getX()
        {
            return data_x;
        }

        public List<double> getY()
        {
            return data_y;
        }

        private static double modelFunction(double x, int variant)
        {
            double result = 0;

            switch (variant)
            {
                case 0:
                    result = 1.1 - 0.003 * x;
                    break;
                case 1:
                    result = 1.8 + 0.014 * x - 0.019 * (x - 13 <= 0 ? 0 : x - 13);
                    break;
                case 2:
                    result = 2.0 + 0.024 * x - 0.011 * (x - 15 <= 0 ? 0 : x - 15);
                    break;
                case 3:
                    result = 4.1 - 0.003 * x + 0.039 * (x - 5 <= 0 ? 0 : x - 5) - 0.034 * (x - 12 <= 0 ? 0 : x - 12);
                    break;
                case 4:
                    result = 2.4 + 0.036 * x - 0.02 * (x - 15 <= 0 ? 0 : x - 15) - 0.021 * (x - 20 <= 0 ? 0 : x - 20);
                    break;
                case 5:
                    result = 4.1 + 0.008 * x - 0.026 * (x - 10 <= 0 ? 0 : x - 10) + 0.03 * (x - 20 <= 0 ? 0 : x - 20) - 0.042 * (x - 23 <= 0 ? 0 : x - 23);
                    break;
                default:
                    result = 3.0 - 0.057 * x + 0.041 * (x - 4 <= 0 ? 0 : x - 4) + 0.021 * (x - 13 <= 0 ? 0 : x - 13) - 0.022 * (x - 23 <= 0 ? 0 : x - 23);
                    break;
            }

            return result;
        }

        private static double generateNormalNoise(Random random, double mean, double sigma)
        {
            return Normal.Sample(mean, sigma);
        }
    }
}
