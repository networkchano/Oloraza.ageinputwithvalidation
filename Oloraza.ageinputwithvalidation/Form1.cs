namespace Oloraza.ageinputwithvalidation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAge_Click(object sender, EventArgs e)
        {
            try { int age = int.Parse(txtAge.Text); if (age < 0) throw new Exception("Age cannot be negative."); lblAgeResult.Text = $"Age accepted: {age}"; }
            catch (FormatException) { lblAgeResult.Text = "Please enter a valid number."; }
            catch (Exception ex)
            {
                lblAgeResult.Text = ex.Message;
            }
        }
    }
}
