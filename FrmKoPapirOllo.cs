namespace WFA25100601;

public partial class FrmKoPapirOllo : Form
{
    private readonly string[] kpo = ["kõ", "papír", "olló"];

    private int jatekosPont  = 0;
    private int gepPont  = 0;

    public FrmKoPapirOllo()
    {
        InitializeComponent();
        btnKo.Click += BtnKPOClick;
        btnPapir.Click += BtnKPOClick;
        btnOllo.Click += BtnKPOClick;
        timer.Tick += TimerTick;
        
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        lblInfo.Text = string.Empty;

        btnKo.Enabled = true;
        btnKo.BackColor = Color.White;
        btnPapir.Enabled = true;
        btnPapir.BackColor = Color.White;
        btnOllo.Enabled = true;
        btnOllo.BackColor = Color.White;

        lblKo.BackColor = Color.White;
        lblOllo.BackColor = Color.White;
        lblPapir.BackColor = Color.White;
        timer.Stop();
    }

    private void BtnKPOClick(object? sender, EventArgs e)
    {
        (sender as Button).BackColor = Color.LightGreen;
        
        string gep = kpo[Random.Shared.Next(2)];
        if (gep == "kõ") lblKo.BackColor = Color.LightGreen;
        else if (gep == "papír") lblPapir.BackColor = Color.LightGreen;
        else if (gep == "olló") lblOllo.BackColor = Color.LightGreen;


        string jatekos = (sender as Control).Text.ToLower();

        if (gep == jatekos)
        {
            lblInfo.ForeColor = Color.Blue;
            lblInfo.Text = "döntentlen forduló!";
        }
        else if ((gep == "kõ" && jatekos == "olló")
            || (gep == "papír" && jatekos == "kõ")
            || (gep == "olló" && jatekos == "papír"))
        {
            lblInfo.ForeColor = Color.Red;
            lblInfo.Text = "ebben a körben a gép nyert!";
            gepPont++;
            lblGepPont.Text = $"{gepPont} pont";
        }
        else
        {
            lblInfo.ForeColor = Color.Green;
            lblInfo.Text = "ezt a kört megnyerted!";
            jatekosPont++;
            lblJatekosPont.Text = $"{jatekosPont} pont";
        }

        btnKo.Enabled = false;
        btnPapir.Enabled = false;
        btnOllo.Enabled = false;

        if (Math.Abs(jatekosPont - gepPont) >= 3)
        {
            if (jatekosPont > gepPont)
                MessageBox.Show(
                    caption: "GYÕZELEM!",
                    text: "megnyerteg a szériát!");
            else MessageBox.Show(
                    caption: "VESZTETTÉL!",
                    text: "elveszítetted a szériát!");

            Application.Exit();
        }

        timer.Start();
    }
}
