using System;
using System.Collections.Generic;
using System.Linq;
public class PsychrometricConstant
{
    private double _atmosphericPressure;
    public double atmosphericPressure
    {
        get { return this._atmosphericPressure; }
        set { this._atmosphericPressure= value; } 
    }
    /// <summary>
    /// Constructor of the PsychrometricConstant component")
    /// </summary>  
    public PsychrometricConstant() { }
    
    public void  CalculateModel(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
    {
        //- Name: PsychrometricConstant -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Psychrometric constant
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
        //- inputs:
    //            * name: atmosphericPressure
    //                          ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 500
    //                          ** max : 1100
    //                          ** default : 1000.0
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: psychrometricConstant
    //                          ** description : psychrometric constant; STICS gamma
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 1
    //                          ** unit : mbar degC-1
    //                          ** uri : https://github.com/SticsRPacks
        double psychrometricConstant;
        psychrometricConstant = 0.65 * atmosphericPressure / 1000.0;
        a.psychrometricConstant= psychrometricConstant;
    }
}