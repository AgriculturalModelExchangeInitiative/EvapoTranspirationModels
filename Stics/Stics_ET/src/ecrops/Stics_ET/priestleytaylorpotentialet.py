# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_priestleytaylorpotentialet(equilibriumEvaporation:float,
         alphaPT:float):
    """
     - Name: PriestleyTaylorPotentialET -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Priestley-Taylor potential evapotranspiration
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: initializations/iniclim.f90 l. 469 (etp_PT_day = eeq * P_alphapt) and l. 480-483 (clamp to 0); the P_codeetp == ETP_PT branch is l. 471-484
                 * Institution: INRAE
                 * ExtendedDescription: Potential evapotranspiration after Priestley and Taylor, in mm d-1, as the one multiplication tetp = eeq * P_alphapt applied to the equilibrium evaporation, then floored at zero (initializations/iniclim.f90 l. 469 and l. 480-483, inside the P_codeetp == ETP_PT branch at l. 471-484; STICS emits history message 202 when the floor is applied). P_alphapt is a STICS station parameter, 1.26 by default, and it is the only place where the advective part of the evaporative demand is represented in this path: there is no vapour pressure deficit and no wind speed anywhere in the chain. The result is a potential evapotranspiration, not a reference-crop ET0; no plant height, LAI or canopy resistance enters it. Unlike the Penman path, this one is sensitive to the protocol ALPHA levels, by construction linearly so. AgMIP ET2 module code STPTXX.
                 * ShortDescription: Priestley-Taylor potential evapotranspiration, the STICS P_codeetp = 4 path: the equilibrium evaporation times alpha, floored at zero. AgMIP ET2 module code STPTXX.
     - inputs:
                 * name: equilibriumEvaporation
                               ** description : equilibrium evaporation; STICS eeq
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : -10
                               ** max : 30
                               ** default : 1.2082
                               ** unit : mm d-1
                               ** uri : https://github.com/SticsRPacks
                 * name: alphaPT
                               ** description : Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 3
                               ** default : 1.26
                               ** unit : 
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: potentialEvapotranspiration
                               ** description : Priestley-Taylor potential evapotranspiration; STICS tetp
                               ** datatype : DOUBLE
                               ** variablecategory : rate
                               ** min : 0
                               ** max : 30
                               ** unit : mm d-1
                               ** uri : https://github.com/SticsRPacks
    """

    potentialEvapotranspiration:float
    potentialEvapotranspiration = priestley_taylor_from_equilibrium(equilibriumEvaporation, alphaPT)
    return potentialEvapotranspiration
#%%CyML Model End%%

def priestley_taylor_from_equilibrium(equilibrium_evaporation:float,
         alpha_pt:float):
    res_cyml:float
    res_cyml = max(equilibrium_evaporation * alpha_pt, 0.0)
    return res_cyml

from ecrops.Printable import Printable
from ecrops.Step import Step


class PriestleyTaylorPotentialET(Step):
    """Generated from Crop2ML ModelUnit PriestleyTaylorPotentialET."""

    namespace = 'priestley_taylor_potential_e_t'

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
            'alphaPT': {'Description': 'Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40', 'Type': 'Number', 'UnitOfMeasure': '', 'Mandatory': 'False'},
        }

    def getinputslist(self):
        return {
            'equilibriumEvaporation': {'Description': 'equilibrium evaporation; STICS eeq', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.priestley_taylor_potential_e_t.inputs.equilibriumEvaporation'},
        }

    def getoutputslist(self):
        return {
            'potentialEvapotranspiration': {'Description': 'Priestley-Taylor potential evapotranspiration; STICS tetp', 'Type': 'Number', 'UnitOfMeasure': 'mm d-1', 'StatusVariable': 'status.priestley_taylor_potential_e_t.rates.potentialEvapotranspiration'},
        }

    def setparameters(self, status):
        model = self._model(status)
        model.parameters.alphaPT = status.allparameters.get('alphaPT', 1.26)
        return status

    def initialize(self, status):
        model = self._model(status)
        return status

    def integrate(self, status):
        # State transitions will be generated from explicit mapping rules.
        return status

    def runstep(self, status):
        model = self._model(status)
        model.rates.potentialEvapotranspiration = model_priestleytaylorpotentialet(model.inputs.equilibriumEvaporation, model.parameters.alphaPT)
        return status

