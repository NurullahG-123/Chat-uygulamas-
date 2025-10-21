using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ChatApp
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Mod seçimi için dialog göster
            var choiceWindow = new Window
            {
                Title = "Chat Uygulaması Mod Seçimi",
                Width = 400,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            var stackPanel = new StackPanel
            {
                Margin = new Thickness(20)
            };

            var titleText = new TextBlock
            {
                Text = "Hangi modu kullanmak istiyorsunuz?",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            };

            var clientButton = new System.Windows.Controls.Button
            {
                Content = "İstemci (Chat'e Katıl)",
                Height = 40,
                Margin = new Thickness(0, 0, 0, 10),
                FontSize = 14
            };

            var serverButton = new System.Windows.Controls.Button
            {
                Content = "Sunucu (Chat Host)",
                Height = 40,
                FontSize = 14
            };

            clientButton.Click += (s, args) =>
            {
                choiceWindow.Close();
                var mainWindow = new MainWindow();
                mainWindow.Show();
            };

            serverButton.Click += (s, args) =>
            {
                choiceWindow.Close();
                var serverWindow = new ServerWindow();
                serverWindow.Show();
            };

            stackPanel.Children.Add(titleText);
            stackPanel.Children.Add(clientButton);
            stackPanel.Children.Add(serverButton);

            choiceWindow.Content = stackPanel;
            choiceWindow.Show();
        }
    }
}
