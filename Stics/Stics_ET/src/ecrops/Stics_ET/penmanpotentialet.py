# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_penmanpotentialet(netRadiation:float,
         latentHeat:float,
         slopeVapourPressure:float,
         psychrometricConstant:float,
         saturationDeficit:float,
         windSpeed:float):
    """
     - Name: PenmanPotentialET -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Penman potential evapotranspiration
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
                 * Institution: INRAE
                 * ExtendedDescription: Potential evapotranspiration after Penman (1948), in mm d-1, as the sum of a radiative and an aerodynamic term weighted by delt / (delt + gamma), then floored at zero (utilities/climate/calpenman.f90 l. 71 and l. 73). STICS keeps the classical Penman wind function 0.26 * (1 + 0.54 * u2) of the 1948 paper rather than the FAO-56 form 900 / (T + 273) * u2, and introduces no surface resistance: this is a potential evaporative demand, not a reference-crop ET0, and neither plant height, nor LAI, nor canopy resistance enters it. STICS names the result etpp and documents it as Potential evapotranspiration as given by Penman formula. The wind speed is used at whatever height it was measured; STICS applies no logarithmic height correction in this path, although the variable it reads is named tvent2m. The floor at zero is reached on cold overcast days when the Brunt longwave loss exceeds the absorbed shortwave. ALPHA does not appear in this formulation, so the three protocol ALPHA levels give identical results for this module. AgMIP ET2 module code STPXXX.
                 * ShortDescription: Penman potential evapotranspiration, the STICS P_codeetp = 2 path, floored at zero. AgMIP ET2 module code STPXXX.
     - inputs:
                 * name: netRadiation
                               ** description : net radiation; STICS rnetpen, protocol NETRAD
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : -20
                               ** max : 40
                               ** default : 2.2186
                               ** unit : MJ m-2 d-1
                               ** uri : https://github.com/SticsRPacks
                 * name: latentHeat
                               ** description : latent heat of vaporisation; STICS L
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : 2
                               ** max : 3
                               ** default : 2.4655
                               ** unit : MJ kg-1
                               ** uri : https://github.com/SticsRPacks
                 * name: slopeVapourPressure
                               ** description : slope of the saturation vapour pressure curve; STICS deltat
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
                 * name: saturationDeficit
                               ** description : saturation vapour pressure deficit; STICS dsat
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 100
                               ** default : 7.0375
                               ** unit : mbar
                               ** uri : https://github.com/SticsRPacks
                 * name: windSpeed
                               ** description : wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 50
                               ** default : 2.0
                               ** unit : m s-1
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: potentialEvapotranspiration
                               ** description : Penman potential evapotranspiration; STICS etpp
                               ** datatype : DOUBLE
                               ** variablecategory : rate
                               ** min : 0
                               ** max : 30
                               ** unit : mm d-1
                               ** uri : https://github.com/SticsRPacks
    """

    potentialEvapotranspiration:float
    potentialEvapotranspiration = penman_from_intermediates(netRadiation, latentHeat, slopeVapourPressure, psychrometricConstant, saturationDeficit, windSpeed)
    return potentialEvapotranspiration
#%%CyML Model End%%

def penman_from_intermediates(net_radiation:float,
         latent_heat:float,
         slope:float,
         psychrometric_constant:float,
         saturation_deficit:float,
         wind_speed:float):
    res_cyml:float
    WIND_FUNCTION_OFFSET:float = 0.26
    WIND_FUNCTION_SLOPE:float = 0.54
    res_cyml = net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (WIND_FUNCTION_OFFSET * (1.0 + (WIND_FUNCTION_SLOPE * wind_speed))) * saturation_deficit)
    res_cyml = max(res_cyml, 0.0)
    return res_cyml

from ecrops.Printable import Printable
from ecrops.Step import Step


class PenmanPotentialET(Step):
    """Generated from Crop2ML ModelUnit PenmanPotentialET."""

    namespace = 'penman_potential_e_t'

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
            'netRadiation': {'Description': 'net radiation; STICS rnetpen, protocol NETRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.netRadiation'},
            'latentHeat': {'Description': 'latent heat of vaporisation; STICS L', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.latentHeat'},
            'slopeVapourPressure': {'Description': 'slope of the saturation vapour pressure curve; STICS deltat', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.slopeVapourPressure'},
            'psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.psychrometricConstant'},
            'saturationDeficit': {'Description': 'saturation vapour pressure deficit; STICS dsat', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.penman_potential_e_t.inputs.saturationDeficit'},
            'windSpeed': {'Description': 'wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here', 'Type': 'Number', 'UnitOfMeasure': 'm s-1', 'StatusVariable': 'status.penman_potential_e_t.inputs.windSpeed'},
        }

    def getoutputslist(self):
        return {
            'potentialEvapotranspiration': {'Description': 'Penman potential evapotranspiration; STICS etpp', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.penman_potential_e_t.rates.potentialEvapotranspiration'},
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
        model.rates.potentialEvapotranspiration = model_penmanpotentialet(model.inputs.netRadiation, model.inputs.latentHeat, model.inputs.slopeVapourPressure, model.inputs.psychrometricConstant, model.inputs.saturationDeficit, model.inputs.windSpeed)
        return status

