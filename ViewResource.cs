namespace MVP_Resource;

public partial class ViewResource : Form, IResourceView
{
    private readonly ResourcePresenter presenter;

    public ViewResource()
    {
        InitializeComponent();
        presenter = new ResourcePresenter(this, new ResourceEfficiency());
    }

    private void btnCalculate_Click(object sender, EventArgs e)
    {
        presenter.Calculate(txtBenefits.Text, txtCost.Text);
    }

    public void SetCoefficient(double coefficient)
    {
        lblResult.Text = $"Коефіцієнт ефективності: {coefficient:F2}";
    }

    public void ShowError(string message)
    {
        lblResult.Text = string.Empty;
        MessageBox.Show(message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
