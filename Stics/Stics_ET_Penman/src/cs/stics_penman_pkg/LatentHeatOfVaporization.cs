using System;
using System.Collections.Generic;
using System.Linq;
public class LatentHeatOfVaporization
{
    private bool _prescribeLatentHeat;
    public bool prescribeLatentHeat
    {
        get { return this._prescribeLatentHeat; }
        set { this._prescribeLatentHeat= value; } 
    }
    private double _latentHeatPrescribed;
    public double latentHeatPrescribed
    {
        get { return this._latentHeatPrescribed; }
        set { this._latentHeatPrescribed= value; } 
    }
    /// <summary>
    /// Constructor of the LatentHeatOfVaporization component")
    /// </summary>  
    public LatentHeatOfVaporization() { }
    
    public void  CalculateModel(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
    {
        //- Name: LatentHeatOfVaporization -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Latent heat of vaporisation
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 58 (L = (2500840 - 2358.6 * tmoy) * 1e-6)
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
        //- inputs:
    //            * name: meanTemperature
    //                          ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : -50
    //                          ** max : 60
    //                          ** default : 15.0
    //                          ** unit : degC
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: prescribeLatentHeat
    //                          ** description : true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : BOOLEAN
    //                          ** default : false
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: latentHeatPrescribed
    //                          ** description : latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 2
    //                          ** max : 3
    //                          ** default : 2.45
    //                          ** unit : MJ kg-1
    //                          ** uri : https://github.com/SticsRPacks
        //- outputs:
    //            * name: latentHeat
    //                          ** description : latent heat of vaporisation; STICS L
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 2
    //                          ** max : 3
    //                          ** unit : MJ kg-1
    //                          ** uri : https://github.com/SticsRPacks
        double meanTemperature = ex.meanTemperature;
        double latentHeat;
        if (prescribeLatentHeat)
        {
            latentHeat = latentHeatPrescribed;
        }
        else
        {
            latentHeat = (2500840.0 - (2358.6 * meanTemperature)) * 1.0e-6;
        }
        a.latentHeat= latentHeat;
    }
}