using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Interactivity;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Attributes;
using ClassIsland.Models.ComponentSettings;
using ClassIsland.Services;
using ReactiveUI;

namespace ClassIsland.Controls.Components;

public class DayWeatherInfo
{
    public string Label { get; set; } = "";
    public string WeatherCode { get; set; } = "";
    public string Temperature { get; set; } = "";
}

[ComponentInfo("CA495086-E297-4BEB-9603-C5C1C1A8551E", "天气简报", "\uf465", "显示当前的天气概况和气象预警。")]
public partial class WeatherComponent : ComponentBase<WeatherComponentSettings>
{
    public IWeatherService WeatherService { get; }

    public SettingsService SettingsService { get; }

    private int _aqiLevel;

    public static readonly DirectProperty<WeatherComponent, int> AqiLevelProperty = AvaloniaProperty.RegisterDirect<WeatherComponent, int>(
        nameof(AqiLevel), o => o.AqiLevel, (o, v) => o.AqiLevel = v);

    public int AqiLevel
    {
        get => _aqiLevel;
        set => SetAndRaise(AqiLevelProperty, ref _aqiLevel, value);
    }

    private List<DayWeatherInfo> _forecastDays = new();
    public static readonly DirectProperty<WeatherComponent, List<DayWeatherInfo>> ForecastDaysProperty = AvaloniaProperty.RegisterDirect<WeatherComponent, List<DayWeatherInfo>>(
        nameof(ForecastDays), o => o.ForecastDays, (o, v) => o.ForecastDays = v);

    public List<DayWeatherInfo> ForecastDays
    {
        get => _forecastDays;
        set => SetAndRaise(ForecastDaysProperty, ref _forecastDays, value);
    }

    private IDisposable? _observer;
    private IDisposable? _settingsObserver;

    public WeatherComponent(IWeatherService weatherService, SettingsService settingsService)
    {
        WeatherService = weatherService;
        SettingsService = settingsService;
        InitializeComponent();
    }

    private void UpdateAqiInfo()
    {
        AqiLevel = SettingsService.Settings.LastWeatherInfo.Aqi.AqiLevel;
    }

    private void UpdateForecastInfo()
    {
        var mask = Settings.ForecastDateOffset;
        var forecastDaily = SettingsService.Settings.LastWeatherInfo.ForecastDaily;
        var current = SettingsService.Settings.LastWeatherInfo.Current;
        var result = new List<DayWeatherInfo>();

        var labels = new[] { "今", "明", "后" };

        for (int i = 0; i < 3; i++)
        {
            var bit = 1 << i;
            if ((mask & bit) == 0) continue;

            var dayInfo = new DayWeatherInfo { Label = labels[i] };

            if (i == 0)
            {
                dayInfo.WeatherCode = current.Weather;
                dayInfo.Temperature = current.Temperature.Value.ToString();
            }
            else
            {
                var weatherList = forecastDaily.Weather.Value;
                var tempList = forecastDaily.Temperature.Value;

                if (weatherList != null && weatherList.Count > i)
                {
                    dayInfo.WeatherCode = weatherList[i].To;
                }
                else
                {
                    dayInfo.WeatherCode = current.Weather;
                }

                if (tempList != null && tempList.Count > i)
                {
                    dayInfo.Temperature = tempList[i].To;
                }
                else
                {
                    dayInfo.Temperature = current.Temperature.Value.ToString();
                }
            }

            result.Add(dayInfo);
        }

        ForecastDays = result;
    }

    private void Control_OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs visualTreeAttachmentEventArgs)
    {
        _observer?.Dispose();
        _observer = SettingsService.Settings.ObservableForProperty(x => x.LastWeatherInfo)
            .Subscribe(_ =>
            {
                UpdateAqiInfo();
                UpdateForecastInfo();
            });

        _settingsObserver?.Dispose();
        _settingsObserver = Settings.ObservableForProperty(x => x.ForecastDateOffset)
            .Subscribe(_ => UpdateForecastInfo());

        UpdateAqiInfo();
        UpdateForecastInfo();
    }

    private void Control_OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs visualTreeAttachmentEventArgs)
    {
        _observer?.Dispose();
        _settingsObserver?.Dispose();
    }
}
