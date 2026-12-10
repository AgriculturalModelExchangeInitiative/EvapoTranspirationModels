# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_slopesaturationvapourpressure(meanTemperature:float):
    """
     - Name: SlopeSaturationVapourPressure -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Slope of the saturation vapour pressure curve
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54 (delt = tvar(t+0.5) - tvar(t-0.5)); tvar at utilities/climate/climate_utils.f90 l. 71-76; degrees_to_rad at utilities/math_utils.f90 l. 8-11
                 * Institution: INRAE
                 * ExtendedDescription: Slope of the saturation vapour pressure curve, in mbar degC-1. STICS does not differentiate its saturation vapour pressure function analytically: it takes the centred finite difference delt = tvar(T + 0.5) - tvar(T - 0.5) over one degree, identically in utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54. The underlying tvar (utilities/climate/climate_utils.f90 l. 71-76) is the Alt (1978) INRA empirical form e_sat(T) = 6.1070 * (1 + sqrt(2) * sin(rad(T / 3)))**8.827, not Magnus or Tetens, so both the slope and its temperature dependence differ slightly from the FAO-56 expression that most other AgMIP ET2 platforms use. The one-degree difference quotient is itself a small approximation of the derivative, second order in the step, and is reproduced here as coded rather than improved. Reported as SLOPE in the protocol, which asks for kPa degC-1: divide by 10.
                 * ShortDescription: Slope of the saturation vapour pressure curve, obtained as a centred finite difference over one degree rather than as the analytical derivative. Reported as SLOPE in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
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
     - outputs:
                 * name: slopeVapourPressure
                               ** description : slope of the saturation vapour pressure curve; STICS delt or deltat
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : 0
                               ** max : 100
                               ** unit : mbar degC-1
                               ** uri : https://github.com/SticsRPacks
    """

    slopeVapourPressure:float
    SLOPE_HALF_INTERVAL:float = 0.5
    slopeVapourPressure = tvar(meanTemperature + SLOPE_HALF_INTERVAL) - tvar(meanTemperature - SLOPE_HALF_INTERVAL)
    return slopeVapourPressure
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


class SlopeSaturationVapourPressure(Step):
    """Generated from Crop2ML ModelUnit SlopeSaturationVapourPressure."""

    namespace = 'slope_saturation_vapour_pressure'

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
            'meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.slope_saturation_vapour_pressure.inputs.meanTemperature'},
        }

    def getoutputslist(self):
        return {
            'slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS delt or deltat', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.slope_saturation_vapour_pressure.outputs.slopeVapourPressure'},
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
        model.outputs.slopeVapourPressure = model_slopesaturationvapourpressure(model.inputs.meanTemperature)
        return status

