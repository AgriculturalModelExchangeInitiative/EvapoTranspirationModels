using System;
using System.Collections.Generic;
using Models.Core;
namespace Models.Crop2ML;

/// <summary>
/// auxiliary variables class of the SticsPriestleyTaylorStd component
/// </summary>
public class SticsPriestleyTaylorStdAuxiliary
{
    private double _slopeVapourPressure;
    private double _netRadiationEquivalentEvaporation;
    private double _psychrometricConstant;
    private double _equilibriumEvaporation;

    /// <summary>
    /// Constructor SticsPriestleyTaylorStdAuxiliary domain class
    /// </summary>
    public SticsPriestleyTaylorStdAuxiliary() { }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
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

    /// <summary>
    /// Gets and sets the slope of the saturation vapour pressure curve; STICS delt
    /// </summary>
    [Description("slope of the saturation vapour pressure curve; STICS delt")] 
    [Units("mbar degC-1")] 
    public double slopeVapourPressure
    {
        get { return this._slopeVapourPressure; }
        set { this._slopeVapourPressure= value; } 
    }

    /// <summary>
    /// Gets and sets the net radiation expressed as a water depth; STICS rnet in calceeq.f90
    /// </summary>
    [Description("net radiation expressed as a water depth; STICS rnet in calceeq.f90")] 
    [Units("mm d-1")] 
    public double netRadiationEquivalentEvaporation
    {
        get { return this._netRadiationEquivalentEvaporation; }
        set { this._netRadiationEquivalentEvaporation= value; } 
    }

    /// <summary>
    /// Gets and sets the psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
    /// </summary>
    [Description("psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10")] 
    [Units("mbar degC-1")] 
    public double psychrometricConstant
    {
        get { return this._psychrometricConstant; }
        set { this._psychrometricConstant= value; } 
    }

    /// <summary>
    /// Gets and sets the equilibrium evaporation; STICS eeq
    /// </summary>
    [Description("equilibrium evaporation; STICS eeq")] 
    [Units("mm d-1")] 
    public double equilibriumEvaporation
    {
        get { return this._equilibriumEvaporation; }
        set { this._equilibriumEvaporation= value; } 
    }

}