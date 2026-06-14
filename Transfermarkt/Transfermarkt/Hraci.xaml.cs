using MySql.Data.MySqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Transfermarkt
{
    public partial class Hraci : Window
    {
        string connectionString = "server=localhost;port=3307;database=transfermarkt;user=root;password=;";

        public Hraci()
        {
            InitializeComponent();
            LoadPlayers();
        }

        private void LoadPlayers()
        {
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"
                    SELECT 
                        p.first_name,
                        p.last_name,
                        p.age,
                        p.nationality,
                        p.position,
                        p.shirt_number,
                        p.market_value,

                        tm.logo AS team_logo

                    FROM players p

                    JOIN teams tm ON tm.team_id = p.current_team_id

                    ORDER BY p.market_value DESC
                ";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string fullName = reader["first_name"].ToString() + " " +
                                      reader["last_name"].ToString();

                    string age = reader["age"].ToString();
                    string nationality = reader["nationality"].ToString();
                    string position = reader["position"].ToString();
                    string number = "#" + reader["shirt_number"].ToString();

                    // MARKET VALUE
                    double marketValue = Convert.ToDouble(reader["market_value"]);
                    double marketValueM = marketValue / 1_000_000;

                    string formattedValue = $"€{marketValueM:0.00}m";

                    // LOGO
                    string logoPath = reader["team_logo"].ToString();

                    // ===== TEMPLATE ROOT =====
                    Grid grid = new Grid
                    {
                        Margin = new Thickness(0, 10, 0, 0)
                    };

                    Border border = new Border
                    {
                        Width = 800,
                        Height = 40,
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#223651")),
                        CornerRadius = new CornerRadius(12),
                        Margin = new Thickness(5),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Center
                    };

                    grid.Children.Add(border);

                    // ===== PLAYER NAME =====
                    Label playerName = new Label
                    {
                        Content = fullName,
                        FontSize = 16,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(68, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(playerName);

                    // ===== AGE =====
                    Label playerAge = new Label
                    {
                        Content = age,
                        FontSize = 16,
                        Margin = new Thickness(271, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(playerAge);

                    // ===== NATIONALITY =====
                    Label playerNationality = new Label
                    {
                        Content = nationality,
                        FontSize = 16,
                        Margin = new Thickness(341, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(playerNationality);

                    // ===== TEAM LOGO =====
                    Image teamLogo = new Image
                    {
                        Height = 25,
                        Margin = new Thickness(469, 15, 404, 15),
                        Source = new BitmapImage(new Uri(logoPath, UriKind.Relative))
                    };

                    grid.Children.Add(teamLogo);

                    // ===== POSITION =====
                    Label playerPosition = new Label
                    {
                        Content = position,
                        FontSize = 16,
                        Margin = new Thickness(542, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(playerPosition);

                    // ===== NUMBER =====
                    Label playerNumber = new Label
                    {
                        Content = number,
                        FontSize = 16,
                        Margin = new Thickness(652, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(playerNumber);

                    // ===== MARKET VALUE =====
                    Label playerValue = new Label
                    {
                        Content = formattedValue,
                        FontSize = 16,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(754, 0, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left
                    };

                    grid.Children.Add(playerValue);

                    // ===== ADD TO UI =====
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
            this.Close();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Hráči_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Prestupy_Click(object sender, RoutedEventArgs e)
        {
            Prestupy okno = new Prestupy();
            okno.Show();
            this.Close();
        }

        private void PridatHrace(object sender, RoutedEventArgs e)
        {
            Window dialog = new Window
            {
                Title = "Přidat hráče",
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

            TextBox txtJmeno = new TextBox();
            TextBox txtPrijmeni = new TextBox();
            TextBox txtVek = new TextBox();
            TextBox txtNarodnost = new TextBox();
            TextBox txtCislo = new TextBox();
            TextBox txtHodnota = new TextBox();

            ComboBox cmbPozice = new ComboBox();
            cmbPozice.Items.Add("Brankář");
            cmbPozice.Items.Add("Obránce");
            cmbPozice.Items.Add("Záložník");
            cmbPozice.Items.Add("Útočník");

            ComboBox cmbKlub = new ComboBox();

            panel.Children.Add(new Label { Content = "Jméno" });
            panel.Children.Add(txtJmeno);

            panel.Children.Add(new Label { Content = "Příjmení" });
            panel.Children.Add(txtPrijmeni);

            panel.Children.Add(new Label { Content = "Věk" });
            panel.Children.Add(txtVek);

            panel.Children.Add(new Label { Content = "Národnost" });
            panel.Children.Add(txtNarodnost);

            panel.Children.Add(new Label { Content = "Klub" });
            panel.Children.Add(cmbKlub);

            panel.Children.Add(new Label { Content = "Pozice" });
            panel.Children.Add(cmbPozice);

            panel.Children.Add(new Label { Content = "Číslo" });
            panel.Children.Add(txtCislo);

            panel.Children.Add(new Label { Content = "Tržní hodnota (€)" });
            panel.Children.Add(txtHodnota);

            Button btnUlozit = new Button
            {
                Content = "Přidat hráče",
                Width = 200,
                Height = 40,
                Margin = new Thickness(20, 20, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            panel.Children.Add(btnUlozit);

            dialog.Content = panel;

            try
            {
                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        @"SELECT team_id, name
                  FROM teams
                  ORDER BY name";

                    MySqlCommand cmd =
                        new MySqlCommand(query, connection);

                    MySqlDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        cmbKlub.Items.Add(new ComboBoxItem
                        {
                            Content = reader["name"].ToString(),
                            Tag = reader["team_id"]
                        });
                    }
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
                    ComboBoxItem selectedClub =
                        (ComboBoxItem)cmbKlub.SelectedItem;

                    if (selectedClub == null)
                    {
                        MessageBox.Show("Vyber klub.");
                        return;
                    }

                    int teamId =
                        Convert.ToInt32(selectedClub.Tag);

                    using (MySqlConnection connection =
                           new MySqlConnection(connectionString))
                    {
                        connection.Open();

                        string insert = @"
                    INSERT INTO players
                    (
                        first_name,
                        last_name,
                        age,
                        nationality,
                        position,
                        shirt_number,
                        market_value,
                        current_team_id
                    )
                    VALUES
                    (
                        @first_name,
                        @last_name,
                        @age,
                        @nationality,
                        @position,
                        @shirt_number,
                        @market_value,
                        @current_team_id
                    )";

                        MySqlCommand cmd =
                            new MySqlCommand(insert, connection);

                        cmd.Parameters.AddWithValue("@first_name", txtJmeno.Text);
                        cmd.Parameters.AddWithValue("@last_name", txtPrijmeni.Text);
                        cmd.Parameters.AddWithValue("@age", Convert.ToInt32(txtVek.Text));
                        cmd.Parameters.AddWithValue("@nationality", txtNarodnost.Text);
                        cmd.Parameters.AddWithValue("@position", cmbPozice.Text);
                        cmd.Parameters.AddWithValue("@shirt_number", Convert.ToInt32(txtCislo.Text));
                        cmd.Parameters.AddWithValue("@market_value", Convert.ToDouble(txtHodnota.Text));
                        cmd.Parameters.AddWithValue("@current_team_id", teamId);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Hráč přidán.");

                    PlayersPanel.Children.Clear();
                    LoadPlayers();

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