using MathNet.Numerics;
using MathNet.Numerics.Distributions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Piecewise_linear_regression_estimation
{
    internal class SLRThorough
    {
        private static List<int> nodes = new List<int>();
        private static List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();
        private static List<double> data_x_res = new List<double>();
        private static List<double> data_y_res = new List<double>();
        private static double elapsedTime;
        public static double GeteLapsedTime()
        {
            return elapsedTime;
        }

        public static List<double> GetYRes()
        {
            return data_y_res;
        }

        //  RangeLengthMin() is the limit for minimum allowed length of a range ;  
        //  a range is indivisible if its length is less than 2*RANGE_LENGTH_MIN ; 
        static public int RangeLengthMin()
        {
            return 2;
        }

        //  the function CanSplitRangeThorough()                          
        //  makes decision whether a given range should be split or not ; 
        //                                                                
        //  a given range is not subdivided if the specified accuracy of  
        //  linear regression has been achieved, otherwise, the function  
        //  searches for the best split point in the range ;              
        //                                                                
        static public bool CanSplitRangeThorough
            (
                //  original dataset                                                
                List<double> data_x,
                List<double> data_y,
                //  the limit for maximum allowed approximation error (tolerance)   
                double devn_max_user,
                //  input range to be split if linear regression is not acceptable  
                RangeIndex idx_range_in,
                //  the position of a split point, when the function returns <true> 
                ref int idx_split_out,
                //  the parameters of linear regression for the given range,        
                //  when the function returns <false>                               
                LinearRegrnParams lr_params_out
            )
        {
            //  compute linear regression and approximation error for input range 
            double error_range_in = double.MaxValue;
            ComputeLinearRegression(data_x, data_y, idx_range_in, lr_params_out, ref error_range_in);

            //  if the approximation is acceptable, input range is not subdivided 
            if (error_range_in < devn_max_user)
                return false;

            //  approximation error for a current split 
            double err_split = double.MaxValue;
            //  the position (index) of a current split 
            int idx_split = -1;
            int idx_a = idx_range_in.idx_a;
            int idx_b = idx_range_in.idx_b;
            int end_offset = RangeLengthMin();

            //  sequential search for the best split point in the input range 
            for (int idx = idx_a + end_offset; idx < idx_b - end_offset; ++idx)
            {
                //  sub-divided ranges 
                RangeIndex range_left = new RangeIndex(idx_a, idx);
                RangeIndex range_right = new RangeIndex(idx, idx_b);

                //  parameters of linear regression in sub-divided ranges 
                LinearRegrnParams lin_regr_left = new LinearRegrnParams(0.0, 0.0);
                LinearRegrnParams lin_regr_right = new LinearRegrnParams(0.0, 0.0);

                //  corresponding approximation errors 
                double err_left = double.MaxValue;
                double err_right = double.MaxValue;

                //  compute linear regression and approximation error in each range 
                ComputeLinearRegression(data_x, data_y, range_left, lin_regr_left, ref err_left);
                ComputeLinearRegression(data_x, data_y, range_right, lin_regr_right, ref err_right);

                //  we use the worst approximation error 
                double err_idx = Math.Max(err_left, err_right);
                //  the smaller error the better split   
                if (err_idx < err_split)
                {
                    err_split = err_idx;
                    idx_split = idx;
                }
            }

            //  check that sub-division is valid,                             
            //  the case of short segment: 2 or 3 data points ;               
            //  if (n==3) required approximation accuracy cannot be reached ; 
            if (idx_split < 0)
                return false;

            idx_split_out = idx_split;
            return true;
        }

        //  the function ComputeLinearRegression() computes parameters of 
        //  linear regression and approximation error                     
        //  for a given range of a given dataset ;                        
        static public void ComputeLinearRegression
            (
                //  original dataset                                     
                List<double> data_x,
                List<double> data_y,
                //  semi-open range [ a , b )                            
                RangeIndex idx_range,
                //  coefficients of linear regression in the given range 
                LinearRegrnParams lin_regr_out,
                //  approximation error                                  
                ref double err_appr_out
            )
        {
            if (idx_range.Length() < RangeLengthMin())
            {
                Console.WriteLine("SLR error: input range is too small");
                return;
            }

            int idx_a = idx_range.idx_a;
            int idx_b = idx_range.idx_b;
            double n_vals = idx_range.Length();
            double sum_x = 0.0;
            double sum_y = 0.0;
            double sum_xx = 0.0;
            double sum_xy = 0.0;

            //  compute the required sums: 
            for (int it = idx_a; it < idx_b; ++it)
            {
                double xi = data_x[it];
                double yi = data_y[it];
                sum_x += xi;
                sum_y += yi;
                sum_xx += xi * xi;
                sum_xy += xi * yi;
            }

            //  compute parameters of linear regression in the given range 
            if (!LinearRegressionParameters(n_vals, sum_x, sum_y, sum_xx, sum_xy, lin_regr_out))
            {
                //  this is a very unusual case for real data  
                Console.WriteLine("SLR: special case error");
                return;
            }

            double coef_a = lin_regr_out.coef_a;
            double coef_b = lin_regr_out.coef_b;

            //  use linear regression obtained to measure approximation error in the given range,          
            //  the error is the maximum of absolute differences between original and approximation values 
            double diff_max = 0.0;
            for (int it = idx_a; it < idx_b; ++it)
            {
                double xi = data_x[it];
                double yi_orig = data_y[it];
                double yi_appr = coef_a + coef_b * xi;

                double diff_i = Math.Abs(yi_orig - yi_appr);
                if (diff_i > diff_max)
                {
                    diff_max = diff_i;
                }
            }

            err_appr_out = diff_max;
        }

        //  the function LinearRegressionParameters() computes parameters of 
        //  linear regression using values of given sums ;                   
        //                                                                   
        //  this function returns <false> for special cases or invalid input 
        //  that should be processed in client code ;                        
        static public bool LinearRegressionParameters
            (
                double n_values,
                double sum_x,
                double sum_y,
                double sum_xx,
                double sum_xy,
                //  the results are                                                            
                //  coefficients a and b of linear function: y = a + b*x ;                     
                //                                                                             
                //  they are solution of the two equations:  a * N     + b * sum_x  = sum_y  ; 
                //                                           a * sum_x + b * sum_xx = sum_xy ; 
                //                                                                             
                LinearRegrnParams lin_regn_out
            )
        {
            //  result for special cases or invalid input parameters 
            lin_regn_out.coef_a = 0.0;
            lin_regn_out.coef_b = 0.0;

            const double TOLER = 1.0e-10;
            //  invalid input n_values:                       
            //      0 is UN-defined case;                     
            //      1 causes division by zero (denom ==0.0) ; 
            if (n_values < 1.0 + TOLER)
                return false;

            double denom = n_values * sum_xx - sum_x * sum_x;

            if (Math.Abs(denom) < TOLER)
            {
                //  the following special cases should be processed in client code:              
                //    1. user data represent a single point ;                                    
                //    2. regression line is vertical: coef_a==INFINITY , coeff_b is UN-defined ; 
                return false;
            }

            //  coefficients for the approximation line: y = a + b*x ;            
            lin_regn_out.coef_a = (sum_y * sum_xx - sum_x * sum_xy) / denom;
            lin_regn_out.coef_b = (n_values * sum_xy - sum_x * sum_y) / denom;
            return true;
        }

        //  implementation specific function-helper for better code re-use, 
        //  it enables us to measure approximations errors in results       
        static public void InterpolateSegments
            (
                List<RangeIndex> vec_ranges,
                List<LinearRegrnParams> vec_LR_params,
                List<double> data_x,
                //  results 
                List<double> data_x_interpol,
                List<double> data_y_interpol
            )
        {
            data_x_interpol.Clear();
            data_y_interpol.Clear();

            int n_ranges = vec_ranges.Count;
            for (int i_rng = 0; i_rng < n_ranges; ++i_rng)
            {
                //  in the current range we only need to interpolate y-data 
                //  using corresponding linear regression                   
                RangeIndex range_i = vec_ranges[i_rng];
                LinearRegrnParams lr_params_i = vec_LR_params[i_rng];

                double coef_a = lr_params_i.coef_a;
                double coef_b = lr_params_i.coef_b;
                int i_start = range_i.idx_a;
                int i_end = range_i.idx_b;
                for (int i = i_start; i < i_end; ++i)
                {
                    double x_i = data_x[i];
                    double y_i = coef_a + coef_b * x_i;

                    data_x_interpol.Add(x_i);
                    data_y_interpol.Add(y_i);
                }
            }
        }

        //  the function to measure the accuracy of an approximation 
        static public double ApproximationErrorY
            (
                List<double> data_y_orig,
                List<double> data_y_approx
            )
        {
            if (data_y_orig.Count != data_y_approx.Count)
            {
                Console.WriteLine("SLR: data size error");
                return double.MaxValue;
            }

            //  the result is max value of abs differences between two matching y values 
            double diff_max = 0.0;
            int n_values = data_y_orig.Count;

            if (n_values < 1)
                return diff_max;

            for (int i = 0; i < n_values; ++i)
            {
                double y_orig_i = data_y_orig[i];
                double y_aprox_i = data_y_approx[i];
                double diff_i = Math.Abs(y_orig_i - y_aprox_i);

                if (diff_i > diff_max)
                    diff_max = diff_i;
            }

            return diff_max;
        }

        //  the function SegmentedRegressionThorough() implements               
        //  algorithm for segmented linear (piecewise) regression, which is     
        //  based on exhaustive sequential search for the best split point ;    
        //                                                                      
        //  the performance of this algorithm is quadratic on average           
        //  and cubic in the worst case ;                                       
        //                                                                      
        //  return value <false> shows that the required approximation accuracy 
        //  has not been achieved ;                                             
        //                                                                      
        static public bool SegmentedRegressionThorough
            (
                //  input dataset:                                             
                //  this function assumes that input x-data are equally spaced 
                List<double> data_x,
                List<double> data_y,
                //  user specified approximation accuracy (tolerance) ;        
                //  this parameter allows to control the total number          
                //  and lengths of segments detected ;                         
                double devn_max
            )
        {
            data_x_res.Clear();
            data_y_res.Clear();

            nodes.Clear();
            coefficients.Clear();

            int size_x = data_x.Count;
            int size_y = data_y.Count;

            if (size_x != size_y)
                return false;

            //  check for indivisible range 
            if (size_x < 2 * RangeLengthMin())
                return false;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            //  ranges (segments) of linear regression 
            List<RangeIndex> vec_ranges = new List<RangeIndex>();
            //  parameters of linear regression in each matching range 
            List<LinearRegrnParams> vec_LR_params = new List<LinearRegrnParams>();

            //  the stage of recursive top-down subvision: 
            //  this processing starts from the entire range of given dataset 
            RangeIndex range_top = new RangeIndex(0, size_x);
            //  the position (index) of a current split point 
            int idx_split = -1;
            //  parameters of linear regression in a current range (segment) 
            LinearRegrnParams lr_params = new LinearRegrnParams(0.0, 0.0);

            Stack<RangeIndex> stack_ranges = new Stack<RangeIndex>();
            stack_ranges.Push(range_top);

            while (stack_ranges.Count > 0)
            {
                range_top = stack_ranges.Pop();

                if (CanSplitRangeThorough(data_x, data_y, devn_max, range_top, ref idx_split, lr_params))
                {
                    //  reverse order of pushing onto stack eliminates re-ordering vec_ranges 
                    //  after this function is completed                                      
                    stack_ranges.Push(new RangeIndex(idx_split, range_top.idx_b));
                    stack_ranges.Push(new RangeIndex(range_top.idx_a, idx_split));
                }
                else
                {
                    //  the range is indivisible, we add it to the result 
                    vec_ranges.Add(new RangeIndex(range_top.idx_a, range_top.idx_b));
                    vec_LR_params.Add(new LinearRegrnParams(lr_params.coef_a, lr_params.coef_b));
                }
            }

            stopwatch.Stop();
            elapsedTime = stopwatch.Elapsed.TotalMilliseconds;
            stopwatch.Reset();

            foreach (var range in vec_ranges)
            {
                nodes.Add(range.idx_a);
            }

            if (vec_ranges.Count > 0)
            {
                nodes.Add(vec_ranges.Last().idx_b - 1);
            }

            foreach (var param in vec_LR_params)
            {
                coefficients.Add(new Tuple<double, double>(param.coef_a, param.coef_b));
            }


            //  interpolate the resulting segmented linear regression 
            //  and verify the accuracy of the approximation          
            List<double> data_x_interpol = new List<double>();
            List<double> data_y_interpol = new List<double>();

            InterpolateSegments(vec_ranges, vec_LR_params, data_x,
                                  data_x_interpol, data_y_interpol);

            double appr_error = ApproximationErrorY(data_y, data_y_interpol);
            /*if (appr_error > devn_max)
                return false;*/

            //  the result of this function when the required accuracy has been achieved 
            data_x_res.AddRange(data_x_interpol);
            data_y_res.AddRange(data_y_interpol);

            return true;
        }

        static public List<int> GetNodes()
        {
            return nodes;
        }

        static public List<Tuple<double, double>> GetCoefficients()
        {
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
}
