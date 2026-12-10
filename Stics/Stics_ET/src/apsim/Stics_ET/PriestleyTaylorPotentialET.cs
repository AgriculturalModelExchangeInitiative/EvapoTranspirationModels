using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: PriestleyTaylorPotentialET -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Priestley-Taylor potential evapotranspiration
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: initializations/iniclim.f90 l. 469 (etp_PT_day = eeq * P_alphapt) and l. 480-483 (clamp to 0); the P_codeetp == ETP_PT branch is l. 471-484
///            * Institution: INRAE
///            * ExtendedDescription: Potential evapotranspiration after Priestley and Taylor, in mm d-1, as the one multiplication tetp = eeq * P_alphapt applied to the equilibrium evaporation, then floored at zero (initializations/iniclim.f90 l. 469 and l. 480-483, inside the P_codeetp == ETP_PT branch at l. 471-484; STICS emits history message 202 when the floor is applied). P_alphapt is a STICS station parameter, 1.26 by default, and it is the only place where the advective part of the evaporative demand is represented in this path: there is no vapour pressure deficit and no wind speed anywhere in the chain. The result is a potential evapotranspiration, not a reference-crop ET0; no plant height, LAI or canopy resistance enters it. Unlike the Penman path, this one is sensitive to the protocol ALPHA levels, by construction linearly so. AgMIP ET2 module code STPTXX.
///            * ShortDescription: Priestley-Taylor potential evapotranspiration, the STICS P_codeetp = 4 path: the equilibrium evaporation times alpha, floored at zero. AgMIP ET2 module code STPTXX.
///- inputs:
///            * name: equilibriumEvaporation
///                          ** description : equilibrium evaporation; STICS eeq
///                          ** inputtype : variable
///                          ** variablecategory : auxiliary
///                          ** datatype : DOUBLE
///                          ** min : -10
///                          ** max : 30
///                          ** default : 1.2082
///                          ** unit : mm d-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: alphaPT
///                          ** description : Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 3
///                          ** default : 1.26
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
///- outputs:
///            * name: potentialEvapotranspiration
///                          ** description : Priestley-Taylor potential evapotranspiration; STICS tetp
///                          ** datatype : DOUBLE
///                          ** variablecategory : rate
///                          ** min : 0
///                          ** max : 30
///                          ** unit : mm d-1
///                          ** uri : https://github.com/SticsRPacks
/// </summary>
public class PriestleyTaylorPotentialET
{

    private double _alphaPT;
    /// <summary>
    /// Gets and sets the Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
    /// </summary>
    [Description("Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40")] 
    [Units("")] 
    //[Crop2ML(datatype="DOUBLE", min=0, max=3, default=1.26, parametercategory=constant, inputtype="parameter")] 
    public double alphaPT
    {
        get { return this._alphaPT; }
        set { this._alphaPT= value; } 
    }

    
    /// <summary>
    /// Constructor of the PriestleyTaylorPotentialET component")
    /// </summary>  
    public PriestleyTaylorPotentialET() { }
    
    /// <summary>
    /// Algorithm of the PriestleyTaylorPotentialET component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double equilibriumEvaporation = a.equilibriumEvaporation;
        double potentialEvapotranspiration;
        potentialEvapotranspiration = priestley_taylor_from_equilibrium(equilibriumEvaporation, alphaPT);
        r.potentialEvapotranspiration = potentialEvapotranspiration;
    }
    /// <summary>
    /// 
    /// </summary>
    public static double priestley_taylor_from_equilibrium(double equilibrium_evaporation, double alpha_pt)
    {
        double res_cyml;
        res_cyml = Math.Max(equilibrium_evaporation * alpha_pt, 0.0);
        return res_cyml;
    }
}