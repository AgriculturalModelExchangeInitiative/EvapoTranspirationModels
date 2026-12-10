# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_psychrometricconstantfromlatentheat(latentHeat:float):
    """
     - Name: PsychrometricConstantFromLatentHeat -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Psychrometric constant paired with the latent heat of vaporisation
                 * Authors: Crop2ML translation for the AgMIP Wheat ET study 2
                 * Reference: AgMIP_Wheat_ET2_phase1_AMEI_protocol.docx, sensitivity-analysis section: "PSYCON (0.0648; 0.0637; 0.0653) with the respective 1st, 2nd and 3rd values of lambda"; fallback is FAO-56 eqn 8
                 * Institution: INRAE
                 * ExtendedDescription: Gives the psychrometric constant that the AgMIP ET2 protocol pairs with each of its three latent-heat levels, so that no caller has to carry the pairing. The protocol prescribes the three couples outright, lambda 2.45 / 2.49 / 2.43 MJ kg-1 with PSYCON 0.0648 / 0.0637 / 0.0653 kPa degC-1, and this unit returns them to the digit, converted to the mbar degC-1 that the STICS chain uses. No continuous formula reproduces all three exactly: each couple implies a slightly different pressure through FAO-56 eqn 8, 97.481 / 97.391 / 97.432 kPa, because the prescribed values are rounded to four decimals. The levels are therefore matched, not computed, and matched exactly: the study prescribes the latent heat, so lambda reaches this unit as the very constant one of the three levels was written with, and no tolerance is needed to recognise it. Anything else is not a protocol level. Outside the three levels the unit returns -1, which is outside the declared range and cannot be mistaken for a psychrometric constant. It does not fall back to FAO-56 eqn 8: a continuous formula reaches the prescribed values only to 0.05 per cent, so it would answer a protocol level with a number that is not the protocol's, and it would hide the one case this unit must make loud. The study prescribes the latent heat, so lambda is always one of the three levels; a value that is not says the caller has left the exercise, most likely by letting LatentHeatOfVaporization compute the latent heat from the daily temperature, and that is worth stopping on rather than smoothing over. This unit replaces PsychrometricConstant wherever the latent heat is a treatment factor: the 0.65 of the STICS formula lumps in a fixed latent heat, so varying lambda while leaving gamma on 0.65 * P / 1000 is internally inconsistent, which is exactly what the protocol pairing repairs.
                 * ShortDescription: Psychrometric constant paired with the latent heat, as the AgMIP ET2 protocol prescribes, in mbar degC-1
     - inputs:
                 * name: latentHeat
                               ** description : latent heat of vaporisation; one of the three AgMIP ET2 treatment levels
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** min : 2.0
                               ** max : 3.0
                               ** default : 2.45
                               ** unit : MJ kg-1
                               ** uri : https://github.com/AgriculturalModelExchangeInitiative
     - outputs:
                 * name: psychrometricConstant
                               ** description : psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : -1
                               ** max : 1
                               ** unit : mbar degC-1
                               ** uri : https://github.com/AgriculturalModelExchangeInitiative
    """

    psychrometricConstant:float
    PROTOCOL_LATENT_HEAT_1:float = 2.45
    PROTOCOL_LATENT_HEAT_2:float = 2.49
    PROTOCOL_LATENT_HEAT_3:float = 2.43
    PROTOCOL_PSYCON_1:float = 0.648
    PROTOCOL_PSYCON_2:float = 0.637
    PROTOCOL_PSYCON_3:float = 0.653
    NOT_A_PROTOCOL_LEVEL:float = -1.0
    if latentHeat == PROTOCOL_LATENT_HEAT_1:
        psychrometricConstant = PROTOCOL_PSYCON_1
    elif latentHeat == PROTOCOL_LATENT_HEAT_2:
        psychrometricConstant = PROTOCOL_PSYCON_2
    elif latentHeat == PROTOCOL_LATENT_HEAT_3:
        psychrometricConstant = PROTOCOL_PSYCON_3
    else:
        psychrometricConstant = NOT_A_PROTOCOL_LEVEL
    return psychrometricConstant
#%%CyML Model End%%

from ecrops.Printable import Printable
from ecrops.Step import Step


class PsychrometricConstantFromLatentHeat(Step):
    """Generated from Crop2ML ModelUnit PsychrometricConstantFromLatentHeat."""

    namespace = 'psychrometric_constant_from_latent_heat'

    def _model(self, status):
        if not hasattr(status, self.namespace):
            setattr(status, self.namespace, Printable())
        model = getattr(status, self.namespace)
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return model

    def getparameterslist(self):
        return {
            'latentHeat': {'Description': 'latent heat of vaporisation; one of the three AgMIP ET2 treatment levels', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'Mandatory': 'False'},
        }

    def getinputslist(self):
        return {
        }

    def getoutputslist(self):
        return {
            'psychrometricConstant': {'Description': 'psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.psychrometric_constant_from_latent_heat.outputs.psychrometricConstant'},
        }

    def setparameters(self, status):
        model = self._model(status)
        model.parameters.latentHeat = status.allparameters.get('latentHeat', 2.45)
        return status

    def initialize(self, status):
        model = self._model(status)
        return status

    def integrate(self, status):
        # State transitions will be generated from explicit mapping rules.
        return status

    def runstep(self, status):
        model = self._model(status)
        model.outputs.psychrometricConstant = model_psychrometricconstantfromlatentheat(model.parameters.latentHeat)
        return status

