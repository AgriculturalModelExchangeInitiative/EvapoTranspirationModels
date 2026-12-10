using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: InsolationFraction -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Relative insolation fraction
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
///            * Institution: INRAE
///            * ExtendedDescription: Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET.
///            * ShortDescription: Relative insolation fraction from the Angstrom-Prescott relationship, clipped to [0, 1], as STICS computes it in calpenman.f90.
///- inputs:
///            * name: globalRadiation
///                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
///                          ** inputtype : variable
///                          ** variablecategory : exogenous
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 50
///                          ** default : 10.0
///                          ** unit : MJ m-2 d-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: extraterrestrialRadiation
///                          ** description : daily extraterrestrial radiation; STICS rgex
///                          ** inputtype : variable
///                          ** variablecategory : auxiliary
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 60
///                          ** default : 20.199
///                          ** unit : MJ m-2 d-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: angstromA
///                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 1
///                          ** default : 0.18
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
///            * name: angstromB
///                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 1
///                          ** default : 0.62
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
///- outputs:
///            * name: insolationFraction
///                          ** description : relative insolation fraction; STICS fracinsol
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : 0
///                          ** max : 1
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
/// </summary>
public class InsolationFraction
{

    private double _angstromA;
    /// <summary>
    /// Gets and sets the offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    /// </summary>
    [Description("offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90")] 
    [Units("")] 
    //[Crop2ML(datatype="DOUBLE", min=0, max=1, default=0.18, parametercategory=constant, inputtype="parameter")] 
    public double angstromA
    {
        get { return this._angstromA; }
        set { this._angstromA= value; } 
    }

    private double _angstromB;
    /// <summary>
    /// Gets and sets the slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    /// </summary>
    [Description("slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90")] 
    [Units("")] 
    //[Crop2ML(datatype="DOUBLE", min=0, max=1, default=0.62, parametercategory=constant, inputtype="parameter")] 
    public double angstromB
    {
        get { return this._angstromB; }
        set { this._angstromB= value; } 
    }

    
    /// <summary>
    /// Constructor of the InsolationFraction component")
    /// </summary>  
    public InsolationFraction() { }
    
    /// <summary>
    /// Algorithm of the InsolationFraction component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double globalRadiation = ex.globalRadiation;
        double extraterrestrialRadiation = a.extraterrestrialRadiation;
        double insolationFraction;
        insolationFraction = (globalRadiation / extraterrestrialRadiation - angstromA) / angstromB;
        insolationFraction = Math.Max(insolationFraction, 0.0);
        insolationFraction = Math.Min(insolationFraction, 1.0);
        a.insolationFraction= insolationFraction;
    }
}