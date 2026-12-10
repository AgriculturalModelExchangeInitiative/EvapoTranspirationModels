using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// exogenous variables class of the SticsPriestleyTaylorStd component
/// </summary>
public class SticsPriestleyTaylorStdExogenous
{
    private double _netRadiation;

    /// <summary>
    /// Constructor SticsPriestleyTaylorStdExogenous domain class
    /// </summary>
    public SticsPriestleyTaylorStdExogenous() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPriestleyTaylorStdExogenous(SticsPriestleyTaylorStdExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
            netRadiation = toCopy.netRadiation;
        }
    }

    /// <summary>
    /// Gets and sets the net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux
    /// </summary>
    [Description("net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux")] 
    [Units("MJ m-2 d-1")] 
    public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
    }

}