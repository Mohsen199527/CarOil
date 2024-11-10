using System.ComponentModel;
using System.Configuration;

namespace CarOil.VieModel
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private string? path;
        private string? backPath;
        private int giftNumber;
        private int skin;

        public string? Path
        {
            get { return path; }
            set
            {
                if (path != value)
                {
                    path = value;
                    OnPropertyChanged(nameof(Path));
                }
            }
        }

        public string? BackupPath
        {
            get { return backPath; }
            set
            {
                if (backPath != value)
                {
                    backPath = value;
                    OnPropertyChanged(nameof(BackupPath));
                }
            }
        }

        public int GiftAfter
        {
            get { return giftNumber; }
            set
            {
                if (giftNumber != value)
                {
                    giftNumber = value;
                    OnPropertyChanged(nameof(GiftAfter));
                }
            }
        }

        public int Skin
        {
            get { return skin; }
            set
            {
                if (skin != value)
                {
                    skin = value;
                    OnPropertyChanged(nameof(Skin));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        public SettingsViewModel()
        {
            LoadSettings();
        }


        private void LoadSettings()
        {
            Path = Properties.Settings.Default.Path;
            BackupPath = Properties.Settings.Default.BackupPath;
            GiftAfter = Properties.Settings.Default.GiftAfter;
            Skin = Properties.Settings.Default.Skin;            
        }

        public void Save()
        {
            Properties.Settings.Default.Path = Path;
            Properties.Settings.Default.BackupPath = BackupPath;
            Properties.Settings.Default.GiftAfter = GiftAfter;
            Properties.Settings.Default.Save();
        }

        public void SaveSkin(int value)
        {
            Properties.Settings.Default.Skin = value;
            Properties.Settings.Default.Save();
        }

    }
}
