namespace Arbitraje
{
    public partial class MainPage : ContentPage
    {
        uint cTeamOne = 0;
        uint cTeamTwo = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnGolTeamOne(object? sender, EventArgs e)
        {
            cTeamOne++;
            lblTeamOne.Text = cTeamOne.ToString();
        }

        private void OnGolTeamTwo(object? sender, EventArgs e)
        {
            cTeamTwo++;
            lblTeamTwo.Text = cTeamTwo.ToString();
        }

        private void OnUndoTeamOne(object? sender, EventArgs e)
        {
            if (cTeamOne > 0)
            {
                cTeamOne--;
                lblTeamOne.Text = cTeamOne.ToString();
            }
        }

        private void OnUndoTeamTwo(object? sender, EventArgs e)
        {
            if (cTeamTwo > 0)
            {
                cTeamTwo--;
                lblTeamTwo.Text = cTeamTwo.ToString();
            }
        }

        private void OnReset(object? sender, EventArgs e)
        {
            cTeamOne = 0;
            cTeamTwo = 0;
            lblTeamOne.Text = "0";
            lblTeamTwo.Text = "0";
        }
    }
}
