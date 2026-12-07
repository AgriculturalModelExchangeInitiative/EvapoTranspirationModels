using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// exogenous variables class of the AMEIRefETPlus component
/// </summary>
public class AMEIRefETPlusExogenous
{
    private double _global_radiation;
    private int _julian_day;
    private double _sunshine_hours;
    private double _max_air_temperature;
    private double _min_air_temperature;
    private double _relative_humidity;
    private double _mean_air_temperature;
    private double _wind_speed;
    private double _wind_speed_height;

    /// <summary>
    /// Constructor AMEIRefETPlusExogenous domain class
    /// </summary>
    public AMEIRefETPlusExogenous() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public AMEIRefETPlusExogenous(AMEIRefETPlusExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            global_radiation = toCopy.global_radiation;
            julian_day = toCopy.julian_day;
            sunshine_hours = toCopy.sunshine_hours;
            max_air_temperature = toCopy.max_air_temperature;
            min_air_temperature = toCopy.min_air_temperature;
            relative_humidity = toCopy.relative_humidity;
            mean_air_temperature = toCopy.mean_air_temperature;
            wind_speed = toCopy.wind_speed;
            wind_speed_height = toCopy.wind_speed_height;
        }
    }

    /// <summary>
    /// Gets and sets the global radiation
    /// </summary>
    [Description("global radiation")] 
    [Units("MJ/m2")] 
    public double global_radiation
    {
        get { return this._global_radiation; }
        set { this._global_radiation= value; } 
    }

    /// <summary>
    /// Gets and sets the day of year
    /// </summary>
    [Description("day of year")] 
    [Units("day")] 
    public int julian_day
    {
        get { return this._julian_day; }
        set { this._julian_day= value; } 
    }

    /// <summary>
    /// Gets and sets the number of sunshine hours
    /// </summary>
    [Description("number of sunshine hours")] 
    [Units("h")] 
    public double sunshine_hours
    {
        get { return this._sunshine_hours; }
        set { this._sunshine_hours= value; } 
    }

    /// <summary>
    /// Gets and sets the daily maximum air temperature
    /// </summary>
    [Description("daily maximum air temperature")] 
    [Units("°C")] 
    public double max_air_temperature
    {
        get { return this._max_air_temperature; }
        set { this._max_air_temperature= value; } 
    }

    /// <summary>
    /// Gets and sets the daily minimum air temperature
    /// </summary>
    [Description("daily minimum air temperature")] 
    [Units("°C")] 
    public double min_air_temperature
    {
        get { return this._min_air_temperature; }
        set { this._min_air_temperature= value; } 
    }

    /// <summary>
    /// Gets and sets the relative humidity
    /// </summary>
    [Description("relative humidity")] 
    [Units("fraction")] 
    public double relative_humidity
    {
        get { return this._relative_humidity; }
        set { this._relative_humidity= value; } 
    }

    /// <summary>
    /// Gets and sets the daily average air temperature
    /// </summary>
    [Description("daily average air temperature")] 
    [Units("°C")] 
    public double mean_air_temperature
    {
        get { return this._mean_air_temperature; }
        set { this._mean_air_temperature= value; } 
    }

    /// <summary>
    /// Gets and sets the wind speed measured at wind speed height
    /// </summary>
    [Description("wind speed measured at wind speed height")] 
    [Units("m/s")] 
    public double wind_speed
    {
        get { return this._wind_speed; }
        set { this._wind_speed= value; } 
    }

    /// <summary>
    /// Gets and sets the height at which the wind speed has been measured
    /// </summary>
    [Description("height at which the wind speed has been measured")] 
    [Units("m")] 
    public double wind_speed_height
    {
        get { return this._wind_speed_height; }
        set { this._wind_speed_height= value; } 
    }

}