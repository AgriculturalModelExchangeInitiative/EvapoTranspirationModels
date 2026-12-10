using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// rate variables class of the SticsPriestleyTaylor component
/// </summary>
public class SticsPriestleyTaylorRate
{
    private double _potentialEvapotranspiration;

    /// <summary>
    /// Constructor SticsPriestleyTaylorRate domain class
    /// </summary>
    public SticsPriestleyTaylorRate() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPriestleyTaylorRate(SticsPriestleyTaylorRate toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            potentialEvapotranspiration = toCopy.potentialEvapotranspiration;
        }
    }

    /// <summary>
    /// Gets and sets the Priestley-Taylor potential evapotranspiration; STICS tetp
    /// </summary>
    [Description("Priestley-Taylor potential evapotranspiration; STICS tetp")] 
    [Units("mm d-1")] 
    public double potentialEvapotranspiration
    {
        get { return this._potentialEvapotranspiration; }
        set { this._potentialEvapotranspiration= value; } 
    }

}