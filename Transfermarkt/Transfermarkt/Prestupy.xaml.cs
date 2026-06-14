using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Transfermarkt
{
    public partial class Prestupy : Window
    {
        string connectionString = "server=localhost;port=3307;database=transfermarkt;user=root;password=;";

        public Prestupy()
        {
            InitializeComponent();
            LoadTransfers();
        }

        private void LoadTransfers()
        {
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"
            SELECT
                p.first_name,
                p.last_name,

                t.transfer_date,
                t.transfer_fee,
                t.player_market_value,

                ft.logo AS from_logo,
                tt.logo AS to_logo

            FROM transfers t

            JOIN players p ON p.player_id = t.player_id
            JOIN teams ft ON ft.team_id = t.from_team_id
            JOIN teams tt ON tt.team_id = t.to_team_id

            ORDER BY t.transfer_date DESC
        ";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string playerName =
                        reader["first_name"].ToString() + " " +
                        reader["last_name"].ToString();

                    DateTime transferDate =
                        Convert.ToDateTime(reader["transfer_date"]);

                    string formattedDate =
                        transferDate.ToString("dd.MM.yyyy");

                    double fee =
                        Convert.ToDouble(reader["transfer_fee"]);

                    string formattedFee =
                        $"€{fee / 1000000:0.00}m";

                    double marketValue =
                        Convert.ToDouble(reader["player_market_value"]);

                    string formattedMarketValue =
                        $"€{marketValue / 1000000:0.00}m";

                    string fromLogo =
                        reader["from_logo"].ToString();

                    string toLogo =
                        reader["to_logo"].ToString();

                    // ===== ROOT =====
                    Grid grid = new Grid
                    {
                        Margin = new Thickness(0, 10, 0, 0)
                    };

                    Border border = new Border
                    {
                        Width = 800,
                        Height = 50,
                        Background = new SolidColorBrush(
                            (Color)ColorConverter.ConvertFromString("#223651")),
                        CornerRadius = new CornerRadius(12),
                        Margin = new Thickness(5),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Center
                    };

                    grid.Children.Add(border);

                    // ===== PLAYER =====
                    Label playerLabel = new Label
                    {
                        Content = playerName,
                        FontSize = 16,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(70, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(playerLabel);

                    // ===== FROM LOGO =====
                    Image fromLogoImage = new Image
                    {
                        Width = 28,
                        Height = 28,
                        Margin = new Thickness(260, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Source = new BitmapImage(
                            new Uri(fromLogo, UriKind.RelativeOrAbsolute))
                    };

                    grid.Children.Add(fromLogoImage);

                    // ===== ARROW =====
                    Label arrow = new Label
                    {
                        Content = "→",
                        FontSize = 18,
                        Margin = new Thickness(310, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(arrow);

                    // ===== TO LOGO =====
                    Image toLogoImage = new Image
                    {
                        Width = 28,
                        Height = 28,
                        Margin = new Thickness(350, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Source = new BitmapImage(
                            new Uri(toLogo, UriKind.RelativeOrAbsolute))
                    };

                    grid.Children.Add(toLogoImage);

                    // ===== DATE =====
                    Label dateLabel = new Label
                    {
                        Content = formattedDate,
                        FontSize = 16,
                        Margin = new Thickness(470, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(dateLabel);

                    // ===== FEE =====
                    Label feeLabel = new Label
                    {
                        Content = formattedFee,
                        FontSize = 16,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(620, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(feeLabel);

                    // ===== MARKET VALUE =====
                    Label marketValueLabel = new Label
                    {
                        Content = formattedMarketValue,
                        FontSize = 16,
                        Margin = new Thickness(750, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(marketValueLabel);

                    PlayersPanel.Children.Add(grid);
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainWindow okno = new MainWindow();
            okno.Show();
            Close();
        }

        private void Týmy_Click(object sender, RoutedEventArgs e)
        {
            Klubyy okno = new Klubyy();
            okno.Show();
            Close();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Hráči_Click(object sender, RoutedEventArgs e)
        {
            Hraci okno = new Hraci();
            okno.Show();
            this.Close();
        }

        private void PridatPrestup(object sender, RoutedEventArgs e)
        {
            Window dialog = new Window
            {
                Title = "Přidat přestup",
                Width = 850,
                Height = 700,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#09172B"))
            };

            StackPanel panel = new StackPanel
            {
                Margin = new Thickness(20)
            };

            ComboBox cmbPlayer = new ComboBox();
            ComboBox cmbFromTeam = new ComboBox();
            ComboBox cmbToTeam = new ComboBox();

            DatePicker dpTransferDate = new DatePicker();

            TextBox txtTransferFee = new TextBox();
            TextBox txtMarketValue = new TextBox();

            panel.Children.Add(new Label { Content = "Hráč" });
            panel.Children.Add(cmbPlayer);

            panel.Children.Add(new Label { Content = "Z týmu" });
            panel.Children.Add(cmbFromTeam);

            panel.Children.Add(new Label { Content = "Do týmu" });
            panel.Children.Add(cmbToTeam);

            panel.Children.Add(new Label { Content = "Datum přestupu" });
            panel.Children.Add(dpTransferDate);

            panel.Children.Add(new Label { Content = "Hodnota přestupu (€)" });
            panel.Children.Add(txtTransferFee);

            panel.Children.Add(new Label { Content = "Tržní hodnota hráče (€)" });
            panel.Children.Add(txtMarketValue);

            Button btnUlozit = new Button
            {
                Content = "Přidat přestup",
                Width = 200,
                Height = 40,
                Margin = new Thickness(20, 20, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            panel.Children.Add(btnUlozit);

            dialog.Content = panel;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // PLAYERS
                    string qPlayers = @"SELECT player_id, first_name, last_name FROM players";
                    MySqlCommand cmdPlayers = new MySqlCommand(qPlayers, connection);
                    MySqlDataReader rPlayers = cmdPlayers.ExecuteReader();

                    while (rPlayers.Read())
                    {
                        cmbPlayer.Items.Add(new ComboBoxItem
                        {
                            Content = $"{rPlayers["first_name"]} {rPlayers["last_name"]}",
                            Tag = rPlayers["player_id"]
                        });
                    }
                    rPlayers.Close();

                    // TEAMS
                    string qTeams = @"SELECT team_id, name FROM teams ORDER BY name";
                    MySqlCommand cmdTeams = new MySqlCommand(qTeams, connection);
                    MySqlDataReader rTeams = cmdTeams.ExecuteReader();

                    while (rTeams.Read())
                    {
                        cmbFromTeam.Items.Add(new ComboBoxItem
                        {
                            Content = rTeams["name"].ToString(),
                            Tag = rTeams["team_id"]
                        });

                        cmbToTeam.Items.Add(new ComboBoxItem
                        {
                            Content = rTeams["name"].ToString(),
                            Tag = rTeams["team_id"]
                        });
                    }
                    rTeams.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            btnUlozit.Click += (s, args) =>
            {
                try
                {
                    if (cmbPlayer.SelectedItem == null ||
                        cmbFromTeam.SelectedItem == null ||
                        cmbToTeam.SelectedItem == null)
                    {
                        MessageBox.Show("Vyplň všechny výběry.");
                        return;
                    }

                    ComboBoxItem playerItem = (ComboBoxItem)cmbPlayer.SelectedItem;
                    ComboBoxItem fromItem = (ComboBoxItem)cmbFromTeam.SelectedItem;
                    ComboBoxItem toItem = (ComboBoxItem)cmbToTeam.SelectedItem;

                    int playerId = Convert.ToInt32(playerItem.Tag);
                    int fromTeamId = Convert.ToInt32(fromItem.Tag);
                    int toTeamId = Convert.ToInt32(toItem.Tag);

                    if (fromTeamId == toTeamId)
                    {
                        MessageBox.Show("Z a Do tým nesmí být stejný.");
                        return;
                    }

                    DateTime transferDate = dpTransferDate.SelectedDate ?? DateTime.Now;

                    double transferFee = 0;
                    double marketValue = 0;

                    if (!string.IsNullOrWhiteSpace(txtTransferFee.Text))
                        transferFee = Convert.ToDouble(txtTransferFee.Text);

                    if (!string.IsNullOrWhiteSpace(txtMarketValue.Text))
                        marketValue = Convert.ToDouble(txtMarketValue.Text);

                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        string insert = @"
                INSERT INTO transfers
                (
                    player_id,
                    from_team_id,
                    to_team_id,
                    transfer_date,
                    transfer_fee,
                    player_market_value
                )
                VALUES
                (
                    @player_id,
                    @from_team_id,
                    @to_team_id,
                    @transfer_date,
                    @transfer_fee,
                    @player_market_value
                )";

                        MySqlCommand cmd = new MySqlCommand(insert, connection);

                        cmd.Parameters.AddWithValue("@player_id", playerId);
                        cmd.Parameters.AddWithValue("@from_team_id", fromTeamId);
                        cmd.Parameters.AddWithValue("@to_team_id", toTeamId);
                        cmd.Parameters.AddWithValue("@transfer_date", transferDate);
                        cmd.Parameters.AddWithValue("@transfer_fee", transferFee);
                        cmd.Parameters.AddWithValue("@player_market_value", marketValue);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Přestup přidán.");

                    PlayersPanel.Children.Clear();
                    LoadTransfers();

                    dialog.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            dialog.Content = panel;
            dialog.ShowDialog();
        }
    }
}