# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_netradiation(globalRadiation:float,
         meanTemperature:float,
         vapourPressure:float,
         insolationFraction:float,
         albedo:float):
    """
     - Name: NetRadiation -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Net radiation
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 63 (Brunt net longwave Rglo) and l. 64 (rnetpen = (1 - 0.2) * trg - Rglo)
                 * Institution: INRAE
                 * ExtendedDescription: Net radiation available to the surface, in MJ m-2 d-1, as STICS computes it in the Penman path (utilities/climate/calpenman.f90 l. 63-64). The net longwave loss follows Brunt, Rglo = 4.9e-9 * (T + 273.16)**4 * (0.1 + 0.9 * fracinsol) * (0.56 - 0.08 * sqrt(e_a)), and is subtracted from the absorbed shortwave (1 - albedo) * Rg. It therefore depends on temperature, on air humidity and on cloudiness, which is the essential structural difference from the Priestley-Taylor path of the same model, where the longwave loss is a constant. STICS hard-codes the albedo at 0.2 in this subroutine; it is exposed here as an input so that the AgMIP ET2 sensitivity analysis can set the ALBEDO levels 0.12, 0.19 and 0.23, with 0.2 as the default that reproduces STICS. Both the net radiation and the net longwave loss are returned, the latter for diagnosis. Reported as NETRAD in the protocol, in the same unit.
                 * ShortDescription: Net radiation as the shortwave balance minus a Brunt-type net longwave loss, which STICS names Rglo. Reported as NETRAD in the AgMIP ET2 protocol, in the same unit.
     - inputs:
                 * name: globalRadiation
                               ** description : global incident shortwave radiation; STICS trg, protocol SRAD
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 50
                               ** default : 10.0
                               ** unit : MJ m-2 d-1
                               ** uri : https://github.com/SticsRPacks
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
                 * name: insolationFraction
                               ** description : relative insolation fraction; STICS fracinsol
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 1
                               ** default : 0.5082
                               ** unit : 
                               ** uri : https://github.com/SticsRPacks
                 * name: albedo
                               ** description : surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 1
                               ** default : 0.2
                               ** unit : 
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: netLongwaveRadiation
                               ** description : net outgoing longwave radiation; STICS Rglo
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : 0
                               ** max : 30
                               ** unit : MJ m-2 d-1
                               ** uri : https://github.com/SticsRPacks
                 * name: netRadiation
                               ** description : net radiation; STICS rnetpen, protocol NETRAD
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : -20
                               ** max : 40
                               ** unit : MJ m-2 d-1
                               ** uri : https://github.com/SticsRPacks
    """

    netLongwaveRadiation:float
    netRadiation:float
    STEFAN_BOLTZMANN_DAILY:float = 4.9e-9
    ZERO_CELSIUS_IN_KELVIN:float = 273.16
    CLOUDINESS_OFFSET:float = 0.1
    CLOUDINESS_SLOPE:float = 0.9
    BRUNT_A:float = 0.56
    BRUNT_B:float = 0.08
    netLongwaveRadiation = STEFAN_BOLTZMANN_DAILY * (pow((meanTemperature + ZERO_CELSIUS_IN_KELVIN), 4) * (CLOUDINESS_OFFSET + (CLOUDINESS_SLOPE * insolationFraction)) * (BRUNT_A - (BRUNT_B * sqrt(vapourPressure))))
    netRadiation = (1.0 - albedo) * globalRadiation - netLongwaveRadiation
    return (netLongwaveRadiation, netRadiation)
#%%CyML Model End%%

from ecrops.Printable import Printable
from ecrops.Step import Step


class NetRadiation(Step):
    """Generated from Crop2ML ModelUnit NetRadiation."""

    namespace = 'net_radiation'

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
            'albedo': {'Description': 'surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23', 'Type': 'Number', 'UnitOfMeasure': '', 'Mandatory': 'False'},
        }

    def getinputslist(self):
        return {
            'globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.net_radiation.inputs.globalRadiation'},
            'meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.net_radiation.inputs.meanTemperature'},
            'vapourPressure': {'Description': 'vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.net_radiation.inputs.vapourPressure'},
            'insolationFraction': {'Description': 'relative insolation fraction; STICS fracinsol', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': 'status.net_radiation.inputs.insolationFraction'},
        }

    def getoutputslist(self):
        return {
            'netLongwaveRadiation': {'Description': 'net outgoing longwave radiation; STICS Rglo', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.net_radiation.outputs.netLongwaveRadiation'},
            'netRadiation': {'Description': 'net radiation; STICS rnetpen, protocol NETRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.net_radiation.outputs.netRadiation'},
        }

    def setparameters(self, status):
        model = self._model(status)
        model.parameters.albedo = status.allparameters.get('albedo', 0.2)
        return status

    def initialize(self, status):
        model = self._model(status)
        return status

    def integrate(self, status):
        # State transitions will be generated from explicit mapping rules.
        return status

    def runstep(self, status):
        model = self._model(status)
        model.outputs.netLongwaveRadiation, model.outputs.netRadiation = model_netradiation(model.inputs.globalRadiation, model.inputs.meanTemperature, model.inputs.vapourPressure, model.inputs.insolationFraction, model.parameters.albedo)
        return status

