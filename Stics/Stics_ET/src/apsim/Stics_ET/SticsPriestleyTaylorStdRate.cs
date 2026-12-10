using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// rate variables class of the SticsPriestleyTaylorStd component
/// </summary>
public class SticsPriestleyTaylorStdRate
{
    private double _potentialEvapotranspiration;

    /// <summary>
    /// Constructor SticsPriestleyTaylorStdRate domain class
    /// </summary>
    public SticsPriestleyTaylorStdRate() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPriestleyTaylorStdRate(SticsPriestleyTaylorStdRate toCopy, bool copyAll) // copy constructor 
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