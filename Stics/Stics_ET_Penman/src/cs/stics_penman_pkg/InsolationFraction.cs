using System;
using System.Collections.Generic;
using System.Linq;
public class InsolationFraction
{
    private double _angstromA;
    public double angstromA
    {
        get { return this._angstromA; }
        set { this._angstromA= value; } 
    }
    private double _angstromB;
    public double angstromB
    {
        get { return this._angstromB; }
        set { this._angstromB= value; } 
    }
    /// <summary>
    /// Constructor of the InsolationFraction component")
    /// </summary>  
    public InsolationFraction() { }
    
    public void  CalculateModel(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
    {
        //- Name: InsolationFraction -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Relative insolation fraction
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
        //- inputs:
    //            * name: globalRadiation
    //                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 50
    //                          ** default : 10.0
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: extraterrestrialRadiation
    //                          ** description : daily extraterrestrial radiation; STICS rgex
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 60
    //                          ** default : 20.199
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromA
    //                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.18
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromB
    //                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.62
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: insolationFraction
    //                          ** description : relative insolation fraction; STICS fracinsol
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 1
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
        double globalRadiation = ex.globalRadiation;
        double extraterrestrialRadiation = a.extraterrestrialRadiation;
        double insolationFraction;
        insolationFraction = (globalRadiation / extraterrestrialRadiation - angstromA) / angstromB;
        insolationFraction = Math.Max(insolationFraction, 0.0);
        insolationFraction = Math.Min(insolationFraction, 1.0);
        a.insolationFraction= insolationFraction;
    }
}