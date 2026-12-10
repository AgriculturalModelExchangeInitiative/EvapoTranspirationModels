using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// exogenous variables class of the SticsPenmanOriginal component
/// </summary>
public class SticsPenmanOriginalExogenous
{
    private double _meanTemperature;
    private double _vapourPressure;
    private int _dayOfYear;
    private double _globalRadiation;
    private double _windSpeed;

    /// <summary>
    /// Constructor SticsPenmanOriginalExogenous domain class
    /// </summary>
    public SticsPenmanOriginalExogenous() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPenmanOriginalExogenous(SticsPenmanOriginalExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            meanTemperature = toCopy.meanTemperature;
            vapourPressure = toCopy.vapourPressure;
            dayOfYear = toCopy.dayOfYear;
            globalRadiation = toCopy.globalRadiation;
            windSpeed = toCopy.windSpeed;
        }
    }

    /// <summary>
    /// Gets and sets the mean air temperature of the day; STICS tmoy, protocol TAVD
    /// </summary>
    [Description("mean air temperature of the day; STICS tmoy, protocol TAVD")] 
    [Units("degC")] 
    public double meanTemperature
    {
        get { return this._meanTemperature; }
        set { this._meanTemperature= value; } 
    }

    /// <summary>
    /// Gets and sets the vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)
    /// </summary>
    [Description("vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)")] 
    [Units("mbar")] 
    public double vapourPressure
    {
        get { return this._vapourPressure; }
        set { this._vapourPressure= value; } 
    }

    /// <summary>
    /// Gets and sets the day of year, 1 to 366; STICS reads it from the simulation date
    /// </summary>
    [Description("day of year, 1 to 366; STICS reads it from the simulation date")] 
    [Units("d")] 
    public int dayOfYear
    {
        get { return this._dayOfYear; }
        set { this._dayOfYear= value; } 
    }

    /// <summary>
    /// Gets and sets the global incident shortwave radiation; STICS trg, protocol SRAD
    /// </summary>
    [Description("global incident shortwave radiation; STICS trg, protocol SRAD")] 
    [Units("MJ m-2 d-1")] 
    public double globalRadiation
    {
        get { return this._globalRadiation; }
        set { this._globalRadiation= value; } 
    }

    /// <summary>
    /// Gets and sets the wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here
    /// </summary>
    [Description("wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here")] 
    [Units("m s-1")] 
    public double windSpeed
    {
        get { return this._windSpeed; }
        set { this._windSpeed= value; } 
    }

}