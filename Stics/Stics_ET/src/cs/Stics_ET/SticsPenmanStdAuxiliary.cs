using System;
using System.Collections.Generic;

public class SticsPenmanStdAuxiliary 
{
    private double _netRadiation;
    private double _slopeVapourPressure;
    private double _saturationDeficit;
    private double _psychrometricConstant;
    
    /// <summary>
    /// Constructor of the SticsPenmanStdAuxiliary component")
    /// </summary>  
    public SticsPenmanStdAuxiliary() { }
    
    
    public SticsPenmanStdAuxiliary(SticsPenmanStdAuxiliary toCopy, bool copyAll) // copy constructor 
    {
        if (copyAll)
        {
    
            netRadiation = toCopy.netRadiation;
            slopeVapourPressure = toCopy.slopeVapourPressure;
            saturationDeficit = toCopy.saturationDeficit;
            psychrometricConstant = toCopy.psychrometricConstant;
        }
    }
    public double netRadiation
    {
        get { return this._netRadiation; }
        set { this._netRadiation= value; } 
    }
    public double slopeVapourPressure
    {
        get { return this._slopeVapourPressure; }
        set { this._slopeVapourPressure= value; } 
    }
    public double saturationDeficit
    {
        get { return this._saturationDeficit; }
        set { this._saturationDeficit= value; } 
    }
    public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }
}