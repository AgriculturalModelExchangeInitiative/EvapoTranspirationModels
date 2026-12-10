using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// exogenous variables class of the SticsPriestleyTaylor component
/// </summary>
public class SticsPriestleyTaylorExogenous
{
    private double _meanTemperature;
    private double _globalRadiation;

    /// <summary>
    /// Constructor SticsPriestleyTaylorExogenous domain class
    /// </summary>
    public SticsPriestleyTaylorExogenous() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPriestleyTaylorExogenous(SticsPriestleyTaylorExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            meanTemperature = toCopy.meanTemperature;
            globalRadiation = toCopy.globalRadiation;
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
    /// Gets and sets the global incident shortwave radiation; STICS trg, protocol SRAD
    /// </summary>
    [Description("global incident shortwave radiation; STICS trg, protocol SRAD")] 
    [Units("MJ m-2 d-1")] 
    public double globalRadiation
    {
        get { return this._globalRadiation; }
        set { this._globalRadiation= value; } 
    }

}