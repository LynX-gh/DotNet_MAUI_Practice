using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiAppTutorial
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private string _gradeInput = string.Empty;
        private string _letterGradeOutput = "-";
        private string _gradeDescription = string.Empty;
        private CancellationTokenSource? _gradeInputDebounceCts;

        public string GradeInput
        {
            get => _gradeInput;
            set
            {
                if (_gradeInput != value)
                {
                    _gradeInput = value;

                    _gradeInputDebounceCts?.Cancel();
                    _gradeInputDebounceCts?.Dispose();
                    _gradeInputDebounceCts = new CancellationTokenSource();
                    _ = DebouncedClearAsync(_gradeInputDebounceCts.Token);

                    OnPropertyChanged();
                }
            }
        }

        public string LetterGradeOutput
        {
            get => _letterGradeOutput;
            set
            {
                if (_letterGradeOutput != value)
                {
                    _letterGradeOutput = value;
                    OnPropertyChanged();
                }
            }
        }

        public string GradeDescription
        {
            get => _gradeDescription;
            set
            {
                if (_gradeDescription != value)
                {
                    _gradeDescription = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand CalculateCommand { get; }

        public MainPageViewModel()
        {
            CalculateCommand = new Command(ExecuteCalculate);
        }

        private async Task DebouncedClearAsync(CancellationToken token)
        {
            try
            {
                await Task.Delay(300, token);
                LetterGradeOutput = "-";
                GradeDescription = string.Empty;
            }
            catch (TaskCanceledException)
            {
                // Ignore canceled debounce
            }
        }

        private async void ExecuteCalculate()
        {
            var mainPage = Application.Current?.MainPage;

            if (string.IsNullOrWhiteSpace(GradeInput))
            {
                if (mainPage != null)
                    await mainPage.DisplayAlertAsync("Invalid Input", "Please enter a numeric grade.", "OK");
                return;
            }

            if (!int.TryParse(GradeInput, out int grade))
            {
                if (mainPage != null)
                    await mainPage.DisplayAlertAsync("Invalid Input", "Please enter a valid integer between 0 and 100.", "OK");
                return;
            }

            if (grade < 0 || grade > 100)
            {
                if (mainPage != null)
                    await mainPage.DisplayAlertAsync("Out of Range", "Grade must be between 0 and 100.", "OK");
                return;
            }

            string letterGrade = GetLetterGrade(grade);
            string description = GetGradeDescription(letterGrade);

            LetterGradeOutput = letterGrade;
            GradeDescription = description;

            SemanticScreenReader.Announce($"Your grade is {letterGrade}. {description}");
        }

        private static string GetLetterGrade(int grade)
        {
            return grade switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };
        }

        private static string GetGradeDescription(string letterGrade)
        {
            return letterGrade switch
            {
                "A" => "Excellent work!",
                "B" => "Good job!",
                "C" => "Satisfactory.",
                "D" => "Passing, but needs improvement.",
                "F" => "Not passing. Please try again.",
                _ => ""
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}