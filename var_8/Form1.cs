namespace var_8
{
    public partial class Form1 : Form
    {
        private Barrier startCalc = new Barrier(5);
        private Barrier endCalc = new Barrier(5);

        private int A = 0;
        private int B = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            new Thread(Generator) { IsBackground = true }.Start();
            new Thread(Sum) { IsBackground = true }.Start();
            new Thread(Diff) { IsBackground = true }.Start();
            new Thread(Prod) { IsBackground = true }.Start();
            new Thread(Quot) { IsBackground = true }.Start();
        }

        private void Generator()
        {
            Random rnd = new Random();
            int delay = rnd.Next(1, 5);

            while (true)
            {
                A = rnd.Next(1, 100);
                B = rnd.Next(1, 100);

                Invoke(new Action(() =>
                {
                    lblA.Text = $"Число A: {A}";
                    lblB.Text = $"Число B: {B}";
                }));

                startCalc.SignalAndWait();
                endCalc.SignalAndWait();

                Thread.Sleep(delay * 1000);
            }
        }

        private void Sum()
        {
            while (true)
            {
                startCalc.SignalAndWait();
                Invoke(new Action(() => lblSum.Text = $"Сумма: {A + B}" ));
                endCalc.SignalAndWait();
            }
        }

        private void Diff()
        {
            while (true)
            {
                startCalc.SignalAndWait();
                Invoke(new Action(() => lblDiff.Text = $"Різниця: {A - B}" ));
                endCalc.SignalAndWait();
            }
        }

        private void Prod()
        {
            while (true)
            {
                startCalc.SignalAndWait();
                Invoke(new Action(() => lblProd.Text = $"Добуток: {A * B}" ));
                endCalc.SignalAndWait();
            }
        }

        private void Quot()
        {
            while (true)
            {
                startCalc.SignalAndWait();
                Invoke(new Action(() => lblQuot.Text = $"Частка: {(double)A / B:F2}" ));
                endCalc.SignalAndWait();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            startCalc.Dispose();
            endCalc.Dispose();
        }
    }
}
