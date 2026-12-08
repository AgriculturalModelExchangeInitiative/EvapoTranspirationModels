using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorExogenous 
{
    private double _meanTemperature;
    private double _globalRadiation;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorExogenous component")
    /// </summary>  
    public SticsPriestleyTaylorExogenous() { }
    
    
    public SticsPriestleyTaylorExogenous(SticsPriestleyTaylorExogenous toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            meanTemperature = toCopy.meanTemperature;
            globalRadiation = toCopy.globalRadiation;
        }
    }
    public double meanTemperature
    {
        get { return this._meanTemperature; }
        set { this._meanTemperature= value; } 
    }
    public double globalRadiation
    {
        get { return this._globalRadiation; }
        set { this._globalRadiation= value; } 
    }
}