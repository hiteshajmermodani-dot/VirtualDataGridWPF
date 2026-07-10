using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using VirtualDataGridWPF.Data;

namespace Sample_Application
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Start with an empty grid (A, B, C... headers)
            GridPanel.Grid.DataSource = VirtualGridCollection.CreateEmpty();

            Debug.WriteLine($"[MainWindow] GridPanel initialized");
            Debug.WriteLine($"[MainWindow] GridPanel.Grid.ParentPanel = {GridPanel.Grid.ParentPanel}");

            // FastGridPanel already has its own toolbar and search bar wired internally
        }

        private void LoadData_Click(object sender, RoutedEventArgs e)
        {
            int rows = int.TryParse(RowCountBox.Text, out var r) ? r : 100000;
            int cols = int.TryParse(ColCountBox.Text, out var c) ? c : 20;

            var sw = Stopwatch.StartNew();
            GridPanel.DataSource = SampleDataGenerator.CreateNumericGrid(rows, cols);
            sw.Stop();
            StatusText.Text = $"Loaded {rows:N0} × {cols} in {sw.ElapsedMilliseconds}ms";
        }

        private void LoadSampleSales_Click(object sender, RoutedEventArgs e)
        {
            GridPanel.DataSource = SampleDataGenerator.CreateSalesData();
            StatusText.Text = "Loaded: Sales Data (500 rows)";
        }

        private void LoadSampleEmployees_Click(object sender, RoutedEventArgs e)
        {
            GridPanel.DataSource = SampleDataGenerator.CreateEmployeeData();
            StatusText.Text = "Loaded: Employee Data (200 rows)";
        }

        private void LoadSampleProducts_Click(object sender, RoutedEventArgs e)
        {
            GridPanel.DataSource = SampleDataGenerator.CreateProductData();
            StatusText.Text = "Loaded: Product Catalog (300 rows)";
        }

        /// <summary>
        /// Loads a small Sales table that demonstrates the formula autocomplete
        /// and built-in aggregate functions (SUM, MIN, MAX, AVERAGE).
        ///
        /// How to use:
        ///  1. Click any empty cell (e.g. row 6, column "Revenue").
        ///  2. Press F2 or just start typing to enter edit mode.
        ///  3. Type  =  — the autocomplete dropdown appears immediately showing
        ///     SUM, MIN, MAX, AVERAGE and all column names (Revenue, Cost, Units).
        ///  4. Type  SU  — the list filters to SUM.  Press Tab or Enter to insert
        ///     "SUM(" into the cell.
        ///  5. Complete the formula, e.g.  =SUM(Revenue1:Revenue5)
        ///     or using individual cells   =Revenue1+Revenue2
        ///     or mixing functions         =MAX(Revenue1,Revenue2,Revenue3)
        ///  6. Press Enter — the formula is evaluated and the result is stored.
        ///
        /// Column-header autocomplete example:
        ///  • Type  =Rev  → dropdown shows "Revenue"
        ///  • Press Tab   → inserts "Revenue " so you can type the row number:
        ///    =Revenue1   resolves to the value in row 1 of the Revenue column.
        /// </summary>
        private void LoadFormulaDemo_Click(object sender, RoutedEventArgs e)
        {
            // Five rows of simple sales data with three named numeric columns
            string[] headers  = ["Revenue", "Cost", "Units"];
            double[,] values  =
            {
                { 12_500, 7_200, 150 },
                { 18_300, 9_100, 210 },
                {  9_750, 5_400,  95 },
                { 22_100, 11_800, 280 },
                { 15_600,  8_300, 175 },
            };

            int rows = values.GetLength(0);
            int cols = values.GetLength(1);

            GridPanel.DataSource = new VirtualGridCollection(
                rows + 5,   // extra empty rows for entering formulas
                cols,
                (r, c) => r < rows && c < cols ? (object)values[r, c] : "",
                headers);

            StatusText.Text =
                "Formula Demo loaded — click a cell, press = and see the autocomplete dropdown";
        }

        /// <summary>
        /// Loads a pure numeric dataset ideal for charting.
        /// Select one or two columns, right-click and choose "Show Chart".
        /// </summary>
        private void LoadNumericSample_Click(object sender, RoutedEventArgs e)
        {
            var data = new ObservableCollection<NumericSample>();
            var rand = new Random(42);

            for (int i = 0; i < 50; i++)
            {
                data.Add(new NumericSample
                         {
                             X = i,
                             Linear = 2.5 * i                 + 10,
                             Sine = 50    * Math.Sin(i * 0.3) + 60,
                             Random = rand.NextDouble() * 100,
                             Quadratic = 0.05           * i * i
                         });
            }

            GridPanel.Grid.Columns.Clear();

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       {
                                           Header = "X", BindingPath = "X", Width = 60,
                                           ColumnType = FastGridColumnType.Numeric
                                       });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       {
                                           Header = "Linear (2.5x+10)", BindingPath = "Linear", Width = 130,
                                           Format = "F1", ColumnType = FastGridColumnType.Numeric
                                       });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       {
                                           Header = "Sine Wave", BindingPath = "Sine", Width = 120, Format = "F2",
                                           ColumnType = FastGridColumnType.Numeric
                                       });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       {
                                           Header = "Random", BindingPath = "Random", Width = 100, Format = "F2",
                                           ColumnType = FastGridColumnType.Numeric
                                       });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       {
                                           Header = "Quadratic (0.05x²)", BindingPath = "Quadratic", Width = 140,
                                           Format = "F2", ColumnType = FastGridColumnType.Numeric
                                       });

            GridPanel.Grid.ItemsSource = data;

            StatusText.Text = "Loaded: Numeric Data (50 rows) — select columns and right-click → Show Chart";
        }

        /// <summary>
        /// Demonstrates using ItemsSource with typed objects + explicit column definitions,
        /// similar to WPF DataGrid usage.
        /// </summary>
        private void LoadObjectBinding_Click(object sender, RoutedEventArgs e)
        {
            // Create a collection of typed objects
            var people = new ObservableCollection<Person>();

            for (int i = 0; i < 500; i++)
            {
                people.Add(new Person
                           {
                               Id = i + 1,
                               FirstName = $"First{i}",
                               LastName = $"Last{i}",
                               Age = 20       + i       % 50,
                               Salary = 30000 + i * 137 % 70000,
                               Department = new[] { "Engineering", "Sales", "HR", "Finance", "Operations" }[i % 5],
                               IsActive = i % 3 != 0
                           });
            }

            // Define columns explicitly (like DataGrid.Columns in XAML)
            GridPanel.Grid.Columns.Clear();

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       { Header = "ID", BindingPath = "Id", Width = 60, IsReadOnly = true });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       { Header = "First Name", BindingPath = "FirstName", Width = 120 });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       { Header = "Last Name", BindingPath = "LastName", Width = 120 });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       {
                                           Header = "Age", BindingPath = "Age", Width = 60,
                                           ColumnType = FastGridColumnType.Numeric
                                       });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       {
                                           Header = "Salary", BindingPath = "Salary", Width = 100, Format = "N0",
                                           ColumnType = FastGridColumnType.Numeric
                                       });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       { Header = "Department", BindingPath = "Department", Width = 130 });

            GridPanel.Grid.Columns.Add(new FastGridColumn
                                       { Header = "Active", BindingPath = "IsActive", Width = 70, IsReadOnly = true });

            // Set ItemsSource - this creates an ObjectDataSource under the hood
            GridPanel.Grid.ItemsSource = people;

            StatusText.Text = "Loaded: 500 Person objects (ItemsSource binding with explicit columns)";
        }
    }

    /// <summary>
    /// Sample model class to demonstrate object binding.
    /// </summary>
    public class Person
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public int Age { get; set; }

        public double Salary { get; set; }

        public string Department { get; set; } = "";

        public bool IsActive { get; set; }
    }

    /// <summary>
    /// Sample model with pure numeric data for charting demonstrations.
    /// </summary>
    public class NumericSample
    {
        public double X { get; set; }

        public double Linear { get; set; }

        public double Sine { get; set; }

        public double Random { get; set; }

        public double Quadratic { get; set; }
    }
}