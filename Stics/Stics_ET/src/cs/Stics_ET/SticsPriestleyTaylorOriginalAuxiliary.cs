using System;
using System.Collections.Generic;

public class SticsPriestleyTaylorOriginalAuxiliary 
{
    private double _psychrometricConstant;
    private double _slopeVapourPressure;
    private double _netRadiationEquivalentEvaporation;
    private double _equilibriumEvaporation;
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorOriginalAuxiliary component")
    /// </summary>  
    public SticsPriestleyTaylorOriginalAuxiliary() { }
    
    
    public SticsPriestleyTaylorOriginalAuxiliary(SticsPriestleyTaylorOriginalAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            psychrometricConstant = toCopy.psychrometricConstant;
            slopeVapourPressure = toCopy.slopeVapourPressure;
            netRadiationEquivalentEvaporation = toCopy.netRadiationEquivalentEvaporation;
            equilibriumEvaporation = toCopy.equilibriumEvaporation;
        }
    }
    public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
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
    public double equilibriumEvaporation
    {
        get { return this._equilibriumEvaporation; }
        set { this._equilibriumEvaporation= value; } 
    }
}