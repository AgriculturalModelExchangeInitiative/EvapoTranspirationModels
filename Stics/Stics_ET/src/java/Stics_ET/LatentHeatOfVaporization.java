import  java.io.*;
import  java.util.*;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
public class LatentHeatOfVaporization
{
    private Boolean prescribeLatentHeat;
    public Boolean getprescribeLatentHeat()
    { return prescribeLatentHeat; }

    public void setprescribeLatentHeat(Boolean _prescribeLatentHeat)
    { this.prescribeLatentHeat= _prescribeLatentHeat; } 
    
    private double latentHeatPrescribed;
    public double getlatentHeatPrescribed()
    { return latentHeatPrescribed; }

    public void setlatentHeatPrescribed(double _latentHeatPrescribed)
    { this.latentHeatPrescribed= _latentHeatPrescribed; } 
    
    public LatentHeatOfVaporization() { }
    public void  Calculate_Model(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a,  SticsPriestleyTaylorStdExogenous ex)
    {
        //- Name: LatentHeatOfVaporization -Version: 1.0, -Time step: 1
        //- Description:
    //            * Title: Latent heat of vaporisation
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 58 (L = (2500840 - 2358.6 * tmoy) * 1e-6)
    //            * Institution: INRAE
    //            * ExtendedDescription: Latent heat of vaporisation of water, in MJ kg-1. STICS computes it as the linear function of air temperature L = (2500840 - 2358.6 * T) * 1e-6 (utilities/climate/calpenman.f90 l. 58), so it is not a parameter there and cannot be set from an input file. The AgMIP ET2 sensitivity analysis nevertheless asks for lambda to be held at 2.45, 2.49 and 2.43 MJ kg-1, so this component exposes a boolean prescribeLatentHeat together with latentHeatPrescribed. The default is false, which reproduces native STICS exactly; a caller that wants a prescribed lambda must say so explicitly, and no lambda level is silently substituted. Note that overriding lambda here does not propagate to the psychrometric constant, which carries its own lumped latent heat in the literal 0.65, nor to the Priestley-Taylor net radiation, which divides by a hard-coded 2.5 MJ kg-1.
    //            * ShortDescription: Latent heat of vaporisation of water, which STICS makes a linear function of air temperature. Setting prescribeLatentHeat imposes a fixed value instead, which is the only way to vary lambda in this formulation.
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
        double meanTemperature = ex.getmeanTemperature();
        double latentHeat;
        double LATENT_HEAT_AT_ZERO_CELSIUS = 2500840.0;
        double LATENT_HEAT_TEMPERATURE_SLOPE = 2358.6;
        double JOULE_TO_MEGAJOULE = 1.0e-6;
        if (prescribeLatentHeat)
        {
            latentHeat = latentHeatPrescribed;
        }
        else
        {
            latentHeat = (LATENT_HEAT_AT_ZERO_CELSIUS - (LATENT_HEAT_TEMPERATURE_SLOPE * meanTemperature)) * JOULE_TO_MEGAJOULE;
        }
        a.setlatentHeat(latentHeat);
    }
}