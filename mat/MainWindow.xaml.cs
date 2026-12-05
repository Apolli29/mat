using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace mat
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int numVariables = 3;
        private int numConstraints = 5;
        private List<List<TextBox>> matrixTextBoxes = new List<List<TextBox>>();
        private List<TextBox> profitTextBoxes = new List<TextBox>();
        private List<TextBox> constraintTextBoxes = new List<TextBox>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeMatrix();
            LoadVariant6();
        }

        private void InitializeMatrix()
        {
            MatrixGrid.Children.Clear();
            matrixTextBoxes.Clear();
            profitTextBoxes.Clear();
            constraintTextBoxes.Clear();
            ProfitPanel.Children.Clear();

            MatrixGrid.ColumnDefinitions.Clear();
            MatrixGrid.RowDefinitions.Clear();

            for (int i = 0; i <= numConstraints; i++)
            {
                MatrixGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            for (int i = 0; i <= numVariables + 1; i++)
            {
                MatrixGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
            }

            TextBlock headerLabel = new TextBlock { Text = "", Margin = new Thickness(5) };
            Grid.SetRow(headerLabel, 0);
            Grid.SetColumn(headerLabel, 0);
            MatrixGrid.Children.Add(headerLabel);

            for (int j = 0; j < numVariables; j++)
            {
                TextBlock header = new TextBlock
                {
                    Text = $"x{j + 1}",
                    Margin = new Thickness(5),
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                Grid.SetRow(header, 0);
                Grid.SetColumn(header, j + 1);
                MatrixGrid.Children.Add(header);
            }

            TextBlock rhsHeader = new TextBlock
            {
                Text = "Фонд времени",
                Margin = new Thickness(5),
                FontWeight = FontWeights.Bold
            };
            Grid.SetRow(rhsHeader, 0);
            Grid.SetColumn(rhsHeader, numVariables + 1);
            MatrixGrid.Children.Add(rhsHeader);

            for (int i = 0; i < numConstraints; i++)
            {
                TextBlock rowLabel = new TextBlock
                {
                    Text = $"Ограничение {i + 1}",
                    Margin = new Thickness(5),
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetRow(rowLabel, i + 1);
                Grid.SetColumn(rowLabel, 0);
                MatrixGrid.Children.Add(rowLabel);

                List<TextBox> row = new List<TextBox>();
                for (int j = 0; j < numVariables; j++)
                {
                    TextBox tb = new TextBox
                    {
                        Margin = new Thickness(2),
                        HorizontalContentAlignment = HorizontalAlignment.Center
                    };
                    row.Add(tb);
                    Grid.SetRow(tb, i + 1);
                    Grid.SetColumn(tb, j + 1);
                    MatrixGrid.Children.Add(tb);
                }

                TextBox rhsTb = new TextBox
                {
                    Margin = new Thickness(2),
                    HorizontalContentAlignment = HorizontalAlignment.Center
                };
                constraintTextBoxes.Add(rhsTb);
                Grid.SetRow(rhsTb, i + 1);
                Grid.SetColumn(rhsTb, numVariables + 1);
                MatrixGrid.Children.Add(rhsTb);
            }

            for (int j = 0; j < numVariables; j++)
            {
                TextBlock profitLabel = new TextBlock
                {
                    Text = $"x{j + 1}",
                    Margin = new Thickness(5, 5, 5, 0),
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                ProfitPanel.Children.Add(profitLabel);

                TextBox tb = new TextBox
                {
                    Width = 50,
                    Margin = new Thickness(2, 0, 10, 0),
                    HorizontalContentAlignment = HorizontalAlignment.Center
                };
                profitTextBoxes.Add(tb);
                ProfitPanel.Children.Add(tb);
            }
        }

        private void LoadVariant6()
        {
            double[,] coefficients = {
                { 6, 1, 0 },
                { 3, 0, 4 },
                { 1, 5, 1 },
                { 0, 3, 4 },
                { 2, 3, 2 }
            };

            double[] rhs = { 60, 80, 80, 50, 56 };
            double[] profit = { 6, 5, 7 };

            for (int i = 0; i < numConstraints; i++)
            {
                for (int j = 0; j < numVariables; j++)
                {
                    matrixTextBoxes.Add(new List<TextBox>());
                }
            }

            int idx = 0;
            for (int i = 0; i < numConstraints; i++)
            {
                for (int j = 0; j < numVariables; j++)
                {
                    var tb = (TextBox)MatrixGrid.Children.OfType<TextBox>().ElementAt(idx);
                    tb.Text = coefficients[i, j].ToString();
                    idx++;
                }
            }

            idx = 0;
            foreach (var tb in MatrixGrid.Children.OfType<TextBox>().Where(t => Grid.GetColumn(t) == numVariables + 1))
            {
                tb.Text = rhs[idx].ToString();
                idx++;
            }

            for (int j = 0; j < numVariables; j++)
            {
                profitTextBoxes[j].Text = profit[j].ToString();
            }
        }

        private void AddVariable_Click(object sender, RoutedEventArgs e)
        {
            numVariables++;
            InitializeMatrix();
        }

        private void RemoveVariable_Click(object sender, RoutedEventArgs e)
        {
            if (numVariables > 1)
            {
                numVariables--;
                InitializeMatrix();
            }
        }

        private void AddConstraint_Click(object sender, RoutedEventArgs e)
        {
            numConstraints++;
            InitializeMatrix();
        }

        private void RemoveConstraint_Click(object sender, RoutedEventArgs e)
        {
            if (numConstraints > 1)
            {
                numConstraints--;
                InitializeMatrix();
            }
        }

        private void Solve_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double[,] A = new double[numConstraints, numVariables];
                double[] b = new double[numConstraints];
                double[] c = new double[numVariables];

                int idx = 0;
                foreach (var tb in MatrixGrid.Children.OfType<TextBox>())
                {
                    int row = Grid.GetRow(tb);
                    int col = Grid.GetColumn(tb);

                    if (row > 0 && col > 0 && col <= numVariables)
                    {
                        A[row - 1, col - 1] = double.Parse(tb.Text);
                    }
                    else if (row > 0 && col == numVariables + 1)
                    {
                        b[row - 1] = double.Parse(tb.Text);
                    }
                }

                for (int j = 0; j < numVariables; j++)
                {
                    c[j] = double.Parse(profitTextBoxes[j].Text);
                }

                SimplexSolver solver = new SimplexSolver(A, b, c);
                var result = solver.Solve();

                DisplayResults(result);
                StatusText.Text = "Решение найдено успешно!";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DisplayResults(SimplexResult result)
        {
            ResultsPanel.Children.Clear();

            TextBlock title = new TextBlock
            {
                Text = "Итерации симплекс-метода:",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            ResultsPanel.Children.Add(title);

            for (int i = 0; i < result.Tables.Count; i++)
            {
                GroupBox iterationBox = new GroupBox
                {
                    Header = $"Таблица {i + 1}",
                    Margin = new Thickness(0, 0, 0, 10)
                };

                Grid tableGrid = new Grid();

                for (int r = 0; r <= result.Tables[i].Length; r++)
                {
                    tableGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                }

                for (int col = 0; col < result.Tables[i][0].Length; col++)
                {
                    tableGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
                }

                for (int r = 0; r < result.Tables[i].Length; r++)
                {
                    for (int col = 0; col < result.Tables[i][r].Length; col++)
                    {
                        TextBlock cell = new TextBlock
                        {
                            Text = result.Tables[i][r][col].ToString("F2"),
                            Margin = new Thickness(2),
                            Padding = new Thickness(3),
                            HorizontalAlignment = HorizontalAlignment.Center,
                            Background = r == result.Tables[i].Length - 1 ? Brushes.LightYellow : Brushes.White
                        };
                        Grid.SetRow(cell, r);
                        Grid.SetColumn(cell, col);
                        tableGrid.Children.Add(cell);
                    }
                }

                iterationBox.Content = tableGrid;
                ResultsPanel.Children.Add(iterationBox);
            }

            GroupBox solutionBox = new GroupBox
            {
                Header = "Оптимальное решение",
                Margin = new Thickness(0, 10, 0, 0)
            };

            StackPanel solutionPanel = new StackPanel { Margin = new Thickness(5) };

            TextBlock solutionTitle = new TextBlock
            {
                Text = "Значения переменных:",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 5)
            };
            solutionPanel.Children.Add(solutionTitle);

            for (int i = 0; i < result.Solution.Length; i++)
            {
                TextBlock varText = new TextBlock
                {
                    Text = $"x{i + 1} = {result.Solution[i]:F2}",
                    Margin = new Thickness(10, 2, 0, 2)
                };
                solutionPanel.Children.Add(varText);
            }

            TextBlock profitText = new TextBlock
            {
                Text = $"\nМаксимальная прибыль: {result.MaxValue:F2}",
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkGreen,
                Margin = new Thickness(0, 10, 0, 0)
            };
            solutionPanel.Children.Add(profitText);

            solutionBox.Content = solutionPanel;
            ResultsPanel.Children.Add(solutionBox);
        }
    }

    public class SimplexSolver
    {
        private double[,] A;
        private double[] b;
        private double[] c;
        private int numVars;
        private int numConstraints;

        public SimplexSolver(double[,] A, double[] b, double[] c)
        {
            this.A = A;
            this.b = b;
            this.c = c;
            this.numVars = A.GetLength(1);
            this.numConstraints = A.GetLength(0);
        }

        public SimplexResult Solve()
        {
            SimplexResult result = new SimplexResult();

            int totalVars = numVars + numConstraints;
            double[,] tableau = new double[numConstraints + 1, totalVars + 1];

            for (int i = 0; i < numConstraints; i++)
            {
                for (int j = 0; j < numVars; j++)
                {
                    tableau[i, j] = A[i, j];
                }
                tableau[i, numVars + i] = 1;
                tableau[i, totalVars] = b[i];
            }

            for (int j = 0; j < numVars; j++)
            {
                tableau[numConstraints, j] = -c[j];
            }

            int maxIterations = 100;
            int iteration = 0;

            while (iteration < maxIterations)
            {
                result.Tables.Add(ExtractTableau(tableau));

                int pivotCol = -1;
                double minVal = 0;
                for (int j = 0; j < totalVars; j++)
                {
                    if (tableau[numConstraints, j] < minVal)
                    {
                        minVal = tableau[numConstraints, j];
                        pivotCol = j;
                    }
                }

                if (pivotCol == -1) break;

                int pivotRow = -1;
                double minRatio = double.MaxValue;
                for (int i = 0; i < numConstraints; i++)
                {
                    if (tableau[i, pivotCol] > 0)
                    {
                        double ratio = tableau[i, totalVars] / tableau[i, pivotCol];
                        if (ratio < minRatio)
                        {
                            minRatio = ratio;
                            pivotRow = i;
                        }
                    }
                }

                if (pivotRow == -1)
                {
                    throw new Exception("Задача не имеет ограниченного решения");
                }

                double pivotElement = tableau[pivotRow, pivotCol];
                for (int j = 0; j <= totalVars; j++)
                {
                    tableau[pivotRow, j] /= pivotElement;
                }

                for (int i = 0; i <= numConstraints; i++)
                {
                    if (i != pivotRow)
                    {
                        double factor = tableau[i, pivotCol];
                        for (int j = 0; j <= totalVars; j++)
                        {
                            tableau[i, j] -= factor * tableau[pivotRow, j];
                        }
                    }
                }

                iteration++;
            }

            result.Solution = new double[numVars];
            for (int j = 0; j < numVars; j++)
            {
                int basicRow = -1;
                for (int i = 0; i < numConstraints; i++)
                {
                    if (Math.Abs(tableau[i, j] - 1) < 1e-6)
                    {
                        bool isBasic = true;
                        for (int k = 0; k < numConstraints; k++)
                        {
                            if (k != i && Math.Abs(tableau[k, j]) > 1e-6)
                            {
                                isBasic = false;
                                break;
                            }
                        }
                        if (isBasic)
                        {
                            basicRow = i;
                            break;
                        }
                    }
                }
                result.Solution[j] = basicRow >= 0 ? tableau[basicRow, totalVars] : 0;
            }

            result.MaxValue = tableau[numConstraints, totalVars];
            result.Tables.Add(ExtractTableau(tableau));

            return result;
        }

        private double[][] ExtractTableau(double[,] tableau)
        {
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);
            double[][] result = new double[rows][];

            for (int i = 0; i < rows; i++)
            {
                result[i] = new double[cols];
                for (int j = 0; j < cols; j++)
                {
                    result[i][j] = tableau[i, j];
                }
            }

            return result;
        }
    }

    public class SimplexResult
    {
        public List<double[][]> Tables { get; set; } = new List<double[][]>();
        public double[] Solution { get; set; }
        public double MaxValue { get; set; }
    }
}