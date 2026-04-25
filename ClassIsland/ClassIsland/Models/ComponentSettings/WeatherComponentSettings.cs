using CommunityToolkit.Mvvm.ComponentModel;

namespace ClassIsland.Models.ComponentSettings;

public class WeatherComponentSettings : ObservableRecipient
{
    private bool _showAlerts = true;

    public bool ShowAlerts
    {
        get => _showAlerts;
        set
        {
            if (value == _showAlerts) return;
            _showAlerts = value;
            OnPropertyChanged();
        }
    }

    private int _alertsTitleShowMode = 1;
    private bool _showRainTime = true;
    private bool _isFuzzyLongRainCountdownEnabled = true;
    private bool _showMainWeatherInfo = true;
    private int _mainWeatherInfoKind = 0;

    public int AlertsTitleShowMode
    {
        get => _alertsTitleShowMode;
        set
        {
            if (value == _alertsTitleShowMode) return;
            _alertsTitleShowMode = value;
            OnPropertyChanged();
        }
    }

    public bool ShowRainTime
    {
        get => _showRainTime;
        set
        {
            if (value == _showRainTime) return;
            _showRainTime = value;
            OnPropertyChanged();
        }
    }

    public bool IsFuzzyLongRainCountdownEnabled
    {
        get => _isFuzzyLongRainCountdownEnabled;
        set
        {
            if (value == _isFuzzyLongRainCountdownEnabled) return;
            _isFuzzyLongRainCountdownEnabled = value;
            OnPropertyChanged();
        }
    }

    public bool ShowMainWeatherInfo
    {
        get => _showMainWeatherInfo;
        set
        {
            if (value == _showMainWeatherInfo) return;
            _showMainWeatherInfo = value;
            OnPropertyChanged();
        }
    }

    private int _forecastDateOffset = 7;

    public int ForecastDateOffset
    {
        get => _forecastDateOffset;
        set
        {
            if (value == _forecastDateOffset) return;
            _forecastDateOffset = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ShowToday));
            OnPropertyChanged(nameof(ShowTomorrow));
            OnPropertyChanged(nameof(ShowDayAfterTomorrow));
        }
    }

    public bool ShowToday
    {
        get => (_forecastDateOffset & 1) != 0;
        set
        {
            if (value == ShowToday) return;
            _forecastDateOffset = value ? (_forecastDateOffset | 1) : (_forecastDateOffset & ~1);
            OnPropertyChanged();
            OnPropertyChanged(nameof(ForecastDateOffset));
        }
    }

    public bool ShowTomorrow
    {
        get => (_forecastDateOffset & 2) != 0;
        set
        {
            if (value == ShowTomorrow) return;
            _forecastDateOffset = value ? (_forecastDateOffset | 2) : (_forecastDateOffset & ~2);
            OnPropertyChanged();
            OnPropertyChanged(nameof(ForecastDateOffset));
        }
    }

    public bool ShowDayAfterTomorrow
    {
        get => (_forecastDateOffset & 4) != 0;
        set
        {
            if (value == ShowDayAfterTomorrow) return;
            _forecastDateOffset = value ? (_forecastDateOffset | 4) : (_forecastDateOffset & ~4);
            OnPropertyChanged();
            OnPropertyChanged(nameof(ForecastDateOffset));
        }
    }

    public int MainWeatherInfoKind
    {
        get => _mainWeatherInfoKind;
        set
        {
            if (value == _mainWeatherInfoKind) return;
            _mainWeatherInfoKind = value;
            OnPropertyChanged();
        }
    }
}
