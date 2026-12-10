# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_saturationvapourpressuredeficit(meanTemperature:float,
         vapourPressure:float):
    """
     - Name: SaturationVapourPressureDeficit -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Saturation vapour pressure deficit
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 56 (dsat = get_dsat(tmoy, tpm)); get_dsat at utilities/climate/climate_utils.f90 l. 111-115; tvar at l. 71-76
                 * Institution: INRAE
                 * ExtendedDescription: Saturation vapour pressure deficit of the air, in mbar, from the STICS function get_dsat (utilities/climate/climate_utils.f90 l. 111-115): dsat = max(0, e_sat(T) - e_a), where e_sat is the same Alt (1978) tvar used for the slope and e_a is the measured vapour pressure. Two consequences matter for the AgMIP ET2 comparison. First, the deficit is computed at the mean daily temperature, not as the FAO-56 average of the deficits at Tmax and Tmin, which biases it low whenever the diurnal range is wide. Second, the floor at zero is active on saturated days and makes the aerodynamic term of the Penman formula vanish rather than go negative. The saturation vapour pressure is also returned, so a caller can recover the deficit convention it needs. Reported as VPD in the protocol, which asks for kPa: divide by 10.
                 * ShortDescription: Vapour pressure deficit of the air, floored at zero, as the STICS function get_dsat computes it. Reported as VPD in the AgMIP ET2 protocol, there in kPa (divide this output by 10).
     - inputs:
                 * name: meanTemperature
                               ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** min : -50
                               ** max : 60
                               ** default : 15.0
                               ** unit : degC
                               ** uri : https://github.com/SticsRPacks
                 * name: vapourPressure
                               ** description : vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 100
                               ** default : 10.0
                               ** unit : mbar
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: saturationDeficit
                               ** description : saturation vapour pressure deficit; STICS dsat
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : 0
                               ** max : 100
                               ** unit : mbar
                               ** uri : https://github.com/SticsRPacks
                 * name: saturationVapourPressure
                               ** description : saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : 0
                               ** max : 200
                               ** unit : mbar
                               ** uri : https://github.com/SticsRPacks
    """

    saturationDeficit:float
    saturationVapourPressure:float
    saturationVapourPressure = tvar(meanTemperature)
    saturationDeficit = max(saturationVapourPressure - vapourPressure, 0.0)
    return (saturationDeficit, saturationVapourPressure)
#%%CyML Model End%%

def tvar(temperature:float):
    res_cyml:float
    PI:float = 3.14159265
    DEGREES_PER_HALF_TURN:float = 180.0
    TVAR_SCALE:float = 6.1070
    TVAR_EXPONENT:float = 8.827
    TVAR_TEMPERATURE_DIVISOR:float = 3.0
    res_cyml = TVAR_SCALE * pow((1.0 + (sqrt(2.0) * sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT)
    return res_cyml

from ecrops.Printable import Printable
from ecrops.Step import Step


class SaturationVapourPressureDeficit(Step):
    """Generated from Crop2ML ModelUnit SaturationVapourPressureDeficit."""

    namespace = 'saturation_vapour_pressure_deficit'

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
        }

    def getinputslist(self):
        return {
            'meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.saturation_vapour_pressure_deficit.inputs.meanTemperature'},
            'vapourPressure': {'Description': 'vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.saturation_vapour_pressure_deficit.inputs.vapourPressure'},
        }

    def getoutputslist(self):
        return {
            'saturationDeficit': {'Description': 'saturation vapour pressure deficit; STICS dsat', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.saturation_vapour_pressure_deficit.outputs.saturationDeficit'},
            'saturationVapourPressure': {'Description': 'saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.saturation_vapour_pressure_deficit.outputs.saturationVapourPressure'},
        }

    def setparameters(self, status):
        model = self._model(status)
        return status

    def initialize(self, status):
        model = self._model(status)
        return status

    def integrate(self, status):
        # State transitions will be generated from explicit mapping rules.
        return status

    def runstep(self, status):
        model = self._model(status)
        model.outputs.saturationDeficit, model.outputs.saturationVapourPressure = model_saturationvapourpressuredeficit(model.inputs.meanTemperature, model.inputs.vapourPressure)
        return status

