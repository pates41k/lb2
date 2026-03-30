using System;

namespace lab2
{
    public class Polynomial
    {
        private int degree;
        private double[] coefficients;

        public static int ObjectCount { get; private set; } = 0;

        public int Degree
        {
            get { return degree; }
            private set { degree = value; }
        }

        public double[] Coefficients
        {
            get { return coefficients; }
            private set { coefficients = value; }
        }

        public Polynomial()
        {
            degree = 0;
            coefficients = new double[] { 0 };
            ObjectCount++;
        }

        public Polynomial(int degree)
        {
            if (degree < 0)
                degree = 0;

            this.degree = degree;
            coefficients = new double[degree + 1];
            ObjectCount++;
        }

        public Polynomial(int degree, double[] coefficients)
        {
            if (degree < 0)
                degree = 0;

            this.degree = degree;
            this.coefficients = new double[degree + 1];

            for (int i = 0; i <= degree && i < coefficients.Length; i++)
            {
                this.coefficients[i] = coefficients[i];
            }

            ObjectCount++;
        }

        public Polynomial(Polynomial other)
        {
            this.degree = other.degree;
            this.coefficients = new double[other.coefficients.Length];

            for (int i = 0; i < other.coefficients.Length; i++)
            {
                this.coefficients[i] = other.coefficients[i];
            }

            ObjectCount++;
        }

        public double this[int index]
        {
            get
            {
                if (index < 0 || index > degree)
                    throw new IndexOutOfRangeException("Невірний індекс");
                return coefficients[index];
            }
            set
            {
                if (index < 0 || index > degree)
                    throw new IndexOutOfRangeException("Невірний індекс");
                coefficients[index] = value;
            }
        }

        public double Evaluate(double x)
        {
            double result = 0;
            for (int i = 0; i <= degree; i++)
            {
                result += coefficients[i] * Math.Pow(x, i);
            }
            return result;
        }

        public double Evaluate(int x)
        {
            return Evaluate((double)x);
        }

        public static Polynomial operator +(Polynomial p1, Polynomial p2)
        {
            int maxDegree = Math.Max(p1.degree, p2.degree);
            double[] newCoefficients = new double[maxDegree + 1];

            for (int i = 0; i <= maxDegree; i++)
            {
                double c1 = (i <= p1.degree) ? p1.coefficients[i] : 0;
                double c2 = (i <= p2.degree) ? p2.coefficients[i] : 0;
                newCoefficients[i] = c1 + c2;
            }

            return new Polynomial(maxDegree, newCoefficients).Normalize();
        }

        public static Polynomial operator -(Polynomial p1, Polynomial p2)
        {
            int maxDegree = Math.Max(p1.degree, p2.degree);
            double[] newCoefficients = new double[maxDegree + 1];

            for (int i = 0; i <= maxDegree; i++)
            {
                double c1 = (i <= p1.degree) ? p1.coefficients[i] : 0;
                double c2 = (i <= p2.degree) ? p2.coefficients[i] : 0;
                newCoefficients[i] = c1 - c2;
            }

            return new Polynomial(maxDegree, newCoefficients).Normalize();
        }

        public static Polynomial operator *(Polynomial p1, Polynomial p2)
        {
            int newDegree = p1.degree + p2.degree;
            double[] newCoefficients = new double[newDegree + 1];

            for (int i = 0; i <= p1.degree; i++)
            {
                for (int j = 0; j <= p2.degree; j++)
                {
                    newCoefficients[i + j] += p1.coefficients[i] * p2.coefficients[j];
                }
            }

            return new Polynomial(newDegree, newCoefficients).Normalize();
        }

        public Polynomial Add(Polynomial other)
        {
            return this + other;
        }

        public Polynomial Subtract(Polynomial other)
        {
            return this - other;
        }

        public Polynomial Multiply(Polynomial other)
        {
            return this * other;
        }

        private Polynomial Normalize()
        {
            int newDegree = degree;

            while (newDegree > 0 && Math.Abs(coefficients[newDegree]) < 0.000001)
            {
                newDegree--;
            }

            if (newDegree != degree)
            {
                double[] newArray = new double[newDegree + 1];
                for (int i = 0; i <= newDegree; i++)
                {
                    newArray[i] = coefficients[i];
                }

                degree = newDegree;
                coefficients = newArray;
            }

            return this;
        }

        public override string ToString()
        {
            string result = "";

            for (int i = degree; i >= 0; i--)
            {
                if (Math.Abs(coefficients[i]) < 0.000001)
                    continue;

                string part = "";

                if (result != "" && coefficients[i] > 0)
                    part += " + ";
                else if (coefficients[i] < 0)
                    part += (result == "") ? "-" : " - ";

                double absCoef = Math.Abs(coefficients[i]);

                if (i == 0)
                {
                    part += absCoef.ToString("0.##");
                }
                else if (i == 1)
                {
                    if (absCoef != 1)
                        part += absCoef.ToString("0.##");
                    part += "x";
                }
                else
                {
                    if (absCoef != 1)
                        part += absCoef.ToString("0.##");
                    part += $"x^{i}";
                }

                result += part;
            }

            if (result == "")
                result = "0";

            return result;
        }
    }
}