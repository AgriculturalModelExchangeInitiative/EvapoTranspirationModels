# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_equilibriumevaporation(slopeVapourPressure:float,
         psychrometricConstant:float,
         netRadiationEquivalentEvaporation:float):
    """
     - Name: EquilibriumEvaporation -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Equilibrium evaporation
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 38 (val = delt / (delt + gamma) * rnet)
                 * Institution: INRAE
                 * ExtendedDescription: Equilibrium evaporation, in mm d-1, the radiative part of the Penman partition taken alone: eeq = delt / (delt + gamma) * Rn, the last line of the STICS function calceeq (utilities/climate/calceeq.f90 l. 38). It is the evaporation that a large, wet, uniform surface would sustain if the air passing over it were in equilibrium with it, so that the aerodynamic term vanishes; Priestley and Taylor observed that real evaporation from such a surface exceeds it by a roughly constant factor, which is the alpha applied downstream. The net radiation entering here is already a water depth, so no division by a latent heat occurs in this component. Because gamma is built from a fixed atmospheric pressure and delt from the mean daily temperature alone, this output depends on the weather only through temperature and global radiation: no humidity, no wind.
                 * ShortDescription: Equilibrium evaporation, the radiative part of the Penman partition, as the STICS function calceeq computes it.
     - inputs:
                 * name: slopeVapourPressure
                               ** description : slope of the saturation vapour pressure curve; STICS delt
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 100
                               ** default : 1.0975
                               ** unit : mbar degC-1
                               ** uri : https://github.com/SticsRPacks
                 * name: psychrometricConstant
                               ** description : psychrometric constant; STICS gamma
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 1
                               ** default : 0.65
                               ** unit : mbar degC-1
                               ** uri : https://github.com/SticsRPacks
                 * name: netRadiationEquivalentEvaporation
                               ** description : net radiation as a water depth; STICS rnet
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : -10
                               ** max : 30
                               ** default : 1.9238
                               ** unit : mm d-1
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: equilibriumEvaporation
                               ** description : equilibrium evaporation; STICS eeq
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : -10
                               ** max : 30
                               ** unit : mm d-1
                               ** uri : https://github.com/SticsRPacks
    """

    equilibriumEvaporation:float
    equilibriumEvaporation = equilibrium_from_intermediates(slopeVapourPressure, psychrometricConstant, netRadiationEquivalentEvaporation)
    return equilibriumEvaporation
#%%CyML Model End%%

def equilibrium_from_intermediates(slope:float,
         psychrometric_constant:float,
         net_radiation:float):
    res_cyml:float
    res_cyml = slope / (slope + psychrometric_constant) * net_radiation
    return res_cyml

from ecrops.Printable import Printable
from ecrops.Step import Step


class EquilibriumEvaporation(Step):
    """Generated from Crop2ML ModelUnit EquilibriumEvaporation."""

    namespace = 'equilibrium_evaporation'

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
            'slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS delt', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.slopeVapourPressure'},
            'psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.psychrometricConstant'},
            'netRadiationEquivalentEvaporation': {'Description': 'net radiation as a water depth; STICS rnet', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.equilibrium_evaporation.inputs.netRadiationEquivalentEvaporation'},
        }

    def getoutputslist(self):
        return {
            'equilibriumEvaporation': {'Description': 'equilibrium evaporation; STICS eeq', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.equilibrium_evaporation.outputs.equilibriumEvaporation'},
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
        model.outputs.equilibriumEvaporation = model_equilibriumevaporation(model.inputs.slopeVapourPressure, model.inputs.psychrometricConstant, model.inputs.netRadiationEquivalentEvaporation)
        return status

