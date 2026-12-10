using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorStdAuxiliary 
{
    private double _slopeVapourPressure;
    private double _netRadiationEquivalentEvaporation;
    private double _psychrometricConstant;
    private double _equilibriumEvaporation;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorStdAuxiliary component")
    /// </summary>  
    public SticsPriestleyTaylorStdAuxiliary() { }
    
    
    public SticsPriestleyTaylorStdAuxiliary(SticsPriestleyTaylorStdAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            slopeVapourPressure = toCopy.slopeVapourPressure;
            netRadiationEquivalentEvaporation = toCopy.netRadiationEquivalentEvaporation;
            psychrometricConstant = toCopy.psychrometricConstant;
            equilibriumEvaporation = toCopy.equilibriumEvaporation;
        }
    }
    public double slopeVapourPressure
    {
        get { return this._slopeVapourPressure; }
        set { this._slopeVapourPressure= value; } 
    }
    public double netRadiationEquivalentEvaporation
    {
        get { return this._netRadiationEquivalentEvaporation; }
        set { this._netRadiationEquivalentEvaporation= value; } 
    }
    public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }
    public double equilibriumEvaporation
    {
        get { return this._equilibriumEvaporation; }
        set { this._equilibriumEvaporation= value; } 
    }
}