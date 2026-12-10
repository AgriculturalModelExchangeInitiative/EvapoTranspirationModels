using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// exogenous variables class of the SticsPenmanStd component
/// </summary>
public class SticsPenmanStdExogenous
{
    private double _windSpeed;

    /// <summary>
    /// Constructor SticsPenmanStdExogenous domain class
    /// </summary>
    public SticsPenmanStdExogenous() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPenmanStdExogenous(SticsPenmanStdExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            windSpeed = toCopy.windSpeed;
        }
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