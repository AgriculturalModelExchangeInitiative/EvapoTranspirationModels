using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: PsychrometricConstant -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Psychrometric constant
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
///            * Institution: INRAE
///            * ExtendedDescription: Psychrometric constant gamma = 0.65 * P_patm / 1000, in mbar degC-1, written with those literal coefficients in two places in STICS, utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52, so the Penman and the Priestley-Taylor paths share it exactly. The 0.65 lumps the specific heat of air, the ratio of molecular weights of water vapour and dry air, and the latent heat of vaporisation at a fixed reference value; it is therefore not recomputed when the latent heat is made to vary, which is a known internal inconsistency of the formulation and not something this translation corrects. The pressure is a STICS station parameter, constant over a simulation, so this output is constant too. Reported as PSYCON in the AgMIP ET2 protocol, which asks for kPa degC-1: divide by 10.
///            * ShortDescription: Psychrometric constant of the air from atmospheric pressure, as STICS computes it identically in calceeq.f90 and calpenman.f90. Reported as PSYCON in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
///- inputs:
///            * name: atmosphericPressure
///                          ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 500
///                          ** max : 1100
///                          ** default : 1000.0
///                          ** unit : mbar
///                          ** uri : https://github.com/SticsRPacks
///- outputs:
///            * name: psychrometricConstant
///                          ** description : psychrometric constant; STICS gamma
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : 0
///                          ** max : 1
///                          ** unit : mbar degC-1
///                          ** uri : https://github.com/SticsRPacks
/// </summary>
public class PsychrometricConstant
{

    private double _atmosphericPressure;
    /// <summary>
    /// Gets and sets the atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
    /// </summary>
    [Description("atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm")] 
    [Units("mbar")] 
    //[Crop2ML(datatype="DOUBLE", min=500, max=1100, default=1000.0, parametercategory=constant, inputtype="parameter")] 
    public double atmosphericPressure
    {
        get { return this._atmosphericPressure; }
        set { this._atmosphericPressure= value; } 
    }

    
    /// <summary>
    /// Constructor of the PsychrometricConstant component")
    /// </summary>  
    public PsychrometricConstant() { }
    
    /// <summary>
    /// Algorithm of the PsychrometricConstant component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double psychrometricConstant;
        double PSYCHROMETRIC_AT_REFERENCE_PRESSURE = 0.65;
        double REFERENCE_PRESSURE = 1000.0;
        psychrometricConstant = PSYCHROMETRIC_AT_REFERENCE_PRESSURE * atmosphericPressure / REFERENCE_PRESSURE;
        a.psychrometricConstant= psychrometricConstant;
    }
}