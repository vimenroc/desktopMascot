using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.IO;
using System.Text.Json;

namespace desktopMascot
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        // ... inside MainWindow.xaml.cs

        private Animation idleAnimation;
        private int currentFrame = 0;
        private DispatcherTimer animationTimer;
        public MainWindow()
        {
            InitializeComponent();
            LoadAnimations();
            StartIdleAnimation();
        }
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
        private void Window_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.ContextMenu.IsOpen = true;
        }

        private void CloseMenuItem_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void LoadAnimations()
        {
            string jsonPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "mascot_animations.json");
            string json = File.ReadAllText(jsonPath);
            var root = JsonSerializer.Deserialize<AnimationRoot>(json);

            idleAnimation = root.animations.FirstOrDefault(a => a.name == "idle");

        }
        private void StartIdleAnimation()
        {
            if (idleAnimation == null) return;

            animationTimer = new DispatcherTimer();
            animationTimer.Interval = TimeSpan.FromMilliseconds(idleAnimation.delay);
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (idleAnimation == null || idleAnimation.frames.Length == 0) return;

            string frameFile = idleAnimation.frames[currentFrame];
            string framePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", frameFile);

            MascotImage.Source = new BitmapImage(new Uri(framePath, UriKind.Absolute));

            currentFrame = (currentFrame + 1) % idleAnimation.frames.Length;
        }
    }
    public class Animation
    {
        public string name { get; set; }
        public string[] frames { get; set; }
        public int delay { get; set; }
    }

    public class AnimationRoot
    {
        public Animation[] animations { get; set; }
    }
}