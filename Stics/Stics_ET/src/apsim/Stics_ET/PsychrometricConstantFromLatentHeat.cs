using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: PsychrometricConstantFromLatentHeat -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Psychrometric constant paired with the latent heat of vaporisation
///            * Authors: Crop2ML translation for the AgMIP Wheat ET study 2
///            * Reference: AgMIP_Wheat_ET2_phase1_AMEI_protocol.docx, sensitivity-analysis section: "PSYCON (0.0648; 0.0637; 0.0653) with the respective 1st, 2nd and 3rd values of lambda"; fallback is FAO-56 eqn 8
///            * Institution: INRAE
///            * ExtendedDescription: Gives the psychrometric constant that the AgMIP ET2 protocol pairs with each of its three latent-heat levels, so that no caller has to carry the pairing. The protocol prescribes the three couples outright, lambda 2.45 / 2.49 / 2.43 MJ kg-1 with PSYCON 0.0648 / 0.0637 / 0.0653 kPa degC-1, and this unit returns them to the digit, converted to the mbar degC-1 that the STICS chain uses. No continuous formula reproduces all three exactly: each couple implies a slightly different pressure through FAO-56 eqn 8, 97.481 / 97.391 / 97.432 kPa, because the prescribed values are rounded to four decimals. The levels are therefore matched, not computed, and matched exactly: the study prescribes the latent heat, so lambda reaches this unit as the very constant one of the three levels was written with, and no tolerance is needed to recognise it. Anything else is not a protocol level. Outside the three levels the unit returns -1, which is outside the declared range and cannot be mistaken for a psychrometric constant. It does not fall back to FAO-56 eqn 8: a continuous formula reaches the prescribed values only to 0.05 per cent, so it would answer a protocol level with a number that is not the protocol's, and it would hide the one case this unit must make loud. The study prescribes the latent heat, so lambda is always one of the three levels; a value that is not says the caller has left the exercise, most likely by letting LatentHeatOfVaporization compute the latent heat from the daily temperature, and that is worth stopping on rather than smoothing over. This unit replaces PsychrometricConstant wherever the latent heat is a treatment factor: the 0.65 of the STICS formula lumps in a fixed latent heat, so varying lambda while leaving gamma on 0.65 * P / 1000 is internally inconsistent, which is exactly what the protocol pairing repairs.
///            * ShortDescription: Psychrometric constant paired with the latent heat, as the AgMIP ET2 protocol prescribes, in mbar degC-1
///- inputs:
///            * name: latentHeat
///                          ** description : latent heat of vaporisation; one of the three AgMIP ET2 treatment levels
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 2.0
///                          ** max : 3.0
///                          ** default : 2.45
///                          ** unit : MJ kg-1
///                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
///- outputs:
///            * name: psychrometricConstant
///                          ** description : psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : -1
///                          ** max : 1
///                          ** unit : mbar degC-1
///                          ** uri : https://github.com/AgriculturalModelExchangeInitiative
/// </summary>
public class PsychrometricConstantFromLatentHeat
{

    private double _latentHeat;
    /// <summary>
    /// Gets and sets the latent heat of vaporisation; one of the three AgMIP ET2 treatment levels
    /// </summary>
    [Description("latent heat of vaporisation; one of the three AgMIP ET2 treatment levels")] 
    [Units("MJ kg-1")] 
    //[Crop2ML(datatype="DOUBLE", min=2.0, max=3.0, default=2.45, parametercategory=constant, inputtype="parameter")] 
    public double latentHeat
    {
        get { return this._latentHeat; }
        set { this._latentHeat= value; } 
    }

    
    /// <summary>
    /// Constructor of the PsychrometricConstantFromLatentHeat component")
    /// </summary>  
    public PsychrometricConstantFromLatentHeat() { }
    
    /// <summary>
    /// Algorithm of the PsychrometricConstantFromLatentHeat component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double psychrometricConstant;
        double PROTOCOL_LATENT_HEAT_1 = 2.45;
        double PROTOCOL_LATENT_HEAT_2 = 2.49;
        double PROTOCOL_LATENT_HEAT_3 = 2.43;
        double PROTOCOL_PSYCON_1 = 0.648;
        double PROTOCOL_PSYCON_2 = 0.637;
        double PROTOCOL_PSYCON_3 = 0.653;
        double NOT_A_PROTOCOL_LEVEL = -1.0;
        if (latentHeat == PROTOCOL_LATENT_HEAT_1)
        {
            psychrometricConstant = PROTOCOL_PSYCON_1;
        }
        else if ( latentHeat == PROTOCOL_LATENT_HEAT_2)
        {
            psychrometricConstant = PROTOCOL_PSYCON_2;
        }
        else if ( latentHeat == PROTOCOL_LATENT_HEAT_3)
        {
            psychrometricConstant = PROTOCOL_PSYCON_3;
        }
        else
        {
            psychrometricConstant = NOT_A_PROTOCOL_LEVEL;
        }
        a.psychrometricConstant= psychrometricConstant;
    }
}