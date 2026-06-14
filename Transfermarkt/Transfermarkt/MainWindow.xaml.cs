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
using MySql.Data.MySqlClient;
using Mysqlx.Cursor;

namespace Transfermarkt
{
    /// <summary>
    /// Interakční logika pro MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
            LoadStatistics();
        }

        string connectionString = "server=localhost;port=3307;database=transfermarkt;user=root;password=;";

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
                t.transfer_date,
                t.transfer_fee,

                ft.logo AS from_logo,
                tt.logo AS to_logo

            FROM transfers t
            JOIN players p ON p.player_id = t.player_id

            JOIN teams ft ON ft.team_id = t.from_team_id
            JOIN teams tt ON tt.team_id = t.to_team_id

            ORDER BY t.transfer_date DESC
            LIMIT 3
        ";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                int index = 0;

                while (reader.Read())
                {
                    // PLAYER NAME
                    string name = reader["first_name"].ToString();
                    string surname = reader["last_name"].ToString();

                    // DATE FORMAT (dd.MM.yyyy)
                    DateTime dateValue = Convert.ToDateTime(reader["transfer_date"]);
                    string date = dateValue.ToString("dd.MM.yyyy");

                    // FEE (€XXX.XXm)
                    double feeValue = Convert.ToDouble(reader["transfer_fee"]);
                    double feeInMillions = feeValue / 1_000_000;
                    string fee = $"€{feeInMillions:0.00}m";

                    // LOGA
                    string fromLogo = reader["from_logo"].ToString();
                    string toLogo = reader["to_logo"].ToString();

                    BitmapImage fromImg = new BitmapImage(new Uri(fromLogo, UriKind.Relative));
                    BitmapImage toImg = new BitmapImage(new Uri(toLogo, UriKind.Relative));

                    // UI MAPPING
                    if (index == 0)
                    {
                        PlayerName.Content = name;
                        PlayerSurname.Content = surname;
                        Date.Content = date;
                        TransferFee.Content = fee;

                        TeamLeft.Source = fromImg;
                        TeamJoined.Source = toImg;
                    }
                    else if (index == 1)
                    {
                        SecondPlayerName.Content = name;
                        SecondPlayerSurname.Content = surname;
                        SecondDate.Content = date;
                        SecondTransferFee.Content = fee;

                        SecondTeamLeft.Source = fromImg;
                        SecondTeamJoined.Source = toImg;
                    }
                    else if (index == 2)
                    {
                        ThirdPlayerName.Content = name;
                        ThirdPlayerNamePlayerSurname.Content = surname;
                        ThirdPlayerNameDate.Content = date;
                        ThirdPlayerNameTransferFee.Content = fee;

                        ThirdTeamLeft.Source = fromImg;
                        ThirdTeamJoined.Source = toImg;
                    }

                    index++;
                }

                connection.Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("MySQL chyba:\n" + ex.Message + "\n\nCode: " + ex.Number);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Obecná chyba:\n" + ex.Message);
            }
        }

        private void LoadStatistics()
        {
            MySqlConnection connection = new MySqlConnection(connectionString);

            try
            {
                connection.Open();

                // ===== PLAYERS =====
                string playersQuery = "SELECT COUNT(*) FROM players";
                MySqlCommand playersCmd = new MySqlCommand(playersQuery, connection);

                int playersCount = Convert.ToInt32(playersCmd.ExecuteScalar());

                // ===== TEAMS =====
                string teamsQuery = "SELECT COUNT(*) FROM teams";
                MySqlCommand teamsCmd = new MySqlCommand(teamsQuery, connection);

                int teamsCount = Convert.ToInt32(teamsCmd.ExecuteScalar());

                // ===== TRANSFERS =====
                string transfersQuery = "SELECT COUNT(*) FROM transfers";
                MySqlCommand transfersCmd = new MySqlCommand(transfersQuery, connection);

                int transfersCount = Convert.ToInt32(transfersCmd.ExecuteScalar());

                // ===== UI =====
                CisloPocetHracu.Text = playersCount.ToString();
                CisloPocetTymu.Text = teamsCount.ToString();
                CisloPocetPrestupu.Text = transfersCount.ToString();

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Button_Click()
        {

        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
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
            Hraci okno = new Hraci();
            okno.Show();
            this.Close();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Prestupy_Click(object sender, RoutedEventArgs e)
        {
            Prestupy okno = new Prestupy();
            okno.Show();
            this.Close();
        }
    }
}
