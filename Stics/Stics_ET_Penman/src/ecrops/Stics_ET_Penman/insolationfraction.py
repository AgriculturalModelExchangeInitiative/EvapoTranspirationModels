# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_insolationfraction(globalRadiation:float,
         extraterrestrialRadiation:float,
         angstromA:float,
         angstromB:float):
    """
     - Name: InsolationFraction -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Relative insolation fraction
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
                 * Institution: INRAE
                 * ExtendedDescription: Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET.
                 * ShortDescription: Relative insolation fraction from the Angstrom-Prescott relationship, clipped to [0, 1], as STICS computes it in calpenman.f90.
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
                 * name: extraterrestrialRadiation
                               ** description : daily extraterrestrial radiation; STICS rgex
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 60
                               ** default : 20.199
                               ** unit : MJ m-2 d-1
                               ** uri : https://github.com/SticsRPacks
                 * name: angstromA
                               ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 1
                               ** default : 0.18
                               ** unit : 
                               ** uri : https://github.com/SticsRPacks
                 * name: angstromB
                               ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** min : 0
                               ** max : 1
                               ** default : 0.62
                               ** unit : 
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: insolationFraction
                               ** description : relative insolation fraction; STICS fracinsol
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : 0
                               ** max : 1
                               ** unit : 
                               ** uri : https://github.com/SticsRPacks
    """

    insolationFraction:float
    insolationFraction = (globalRadiation / extraterrestrialRadiation - angstromA) / angstromB
    insolationFraction = max(insolationFraction, 0.0)
    insolationFraction = min(insolationFraction, 1.0)
    return insolationFraction
#%%CyML Model End%%

from ecrops.Printable import Printable
from ecrops.Step import Step


class InsolationFraction(Step):
    """Generated from Crop2ML ModelUnit InsolationFraction."""

    namespace = 'insolation_fraction'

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
            'angstromA': {'Description': 'offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90', 'Type': 'Number', 'UnitOfMeasure': '', 'Mandatory': 'False'},
            'angstromB': {'Description': 'slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90', 'Type': 'Number', 'UnitOfMeasure': '', 'Mandatory': 'False'},
        }

    def getinputslist(self):
        return {
            'globalRadiation': {'Description': 'global incident shortwave radiation; STICS trg, protocol SRAD', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.insolation_fraction.inputs.globalRadiation'},
            'extraterrestrialRadiation': {'Description': 'daily extraterrestrial radiation; STICS rgex', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.insolation_fraction.inputs.extraterrestrialRadiation'},
        }

    def getoutputslist(self):
        return {
            'insolationFraction': {'Description': 'relative insolation fraction; STICS fracinsol', 'Type': 'Number', 'UnitOfMeasure': '', 'StatusVariable': 'status.insolation_fraction.outputs.insolationFraction'},
        }

    def setparameters(self, status):
        model = self._model(status)
        model.parameters.angstromA = status.allparameters.get('angstromA', 0.18)
        model.parameters.angstromB = status.allparameters.get('angstromB', 0.62)
        return status

    def initialize(self, status):
        model = self._model(status)
        return status

    def integrate(self, status):
        # State transitions will be generated from explicit mapping rules.
        return status

    def runstep(self, status):
        model = self._model(status)
        model.outputs.insolationFraction = model_insolationfraction(model.inputs.globalRadiation, model.inputs.extraterrestrialRadiation, model.parameters.angstromA, model.parameters.angstromB)
        return status

