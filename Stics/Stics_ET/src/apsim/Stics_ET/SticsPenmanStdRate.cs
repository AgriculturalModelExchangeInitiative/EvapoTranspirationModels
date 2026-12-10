using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// rate variables class of the SticsPenmanStd component
/// </summary>
public class SticsPenmanStdRate
{
    private double _potentialEvapotranspiration;

    /// <summary>
    /// Constructor SticsPenmanStdRate domain class
    /// </summary>
    public SticsPenmanStdRate() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPenmanStdRate(SticsPenmanStdRate toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            potentialEvapotranspiration = toCopy.potentialEvapotranspiration;
        }
    }

    /// <summary>
    /// Gets and sets the Penman potential evapotranspiration; STICS etpp
    /// </summary>
    [Description("Penman potential evapotranspiration; STICS etpp")] 
    [Units("mm d-1")] 
    public double potentialEvapotranspiration
    {
        get { return this._potentialEvapotranspiration; }
        set { this._potentialEvapotranspiration= value; } 
    }

}