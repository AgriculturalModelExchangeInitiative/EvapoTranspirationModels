# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_psychrometricconstant(atmosphericPressure:float):
    """
     - Name: PsychrometricConstant -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Psychrometric constant
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
                 * Institution: INRAE
                 * ExtendedDescription: Psychrometric constant gamma = 0.65 * P_patm / 1000, in mbar degC-1, written with those literal coefficients in two places in STICS, utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52, so the Penman and the Priestley-Taylor paths share it exactly. The 0.65 lumps the specific heat of air, the ratio of molecular weights of water vapour and dry air, and the latent heat of vaporisation at a fixed reference value; it is therefore not recomputed when the latent heat is made to vary, which is a known internal inconsistency of the formulation and not something this translation corrects. The pressure is a STICS station parameter, constant over a simulation, so this output is constant too. Reported as PSYCON in the AgMIP ET2 protocol, which asks for kPa degC-1: divide by 10.
                 * ShortDescription: Psychrometric constant of the air from atmospheric pressure, as STICS computes it identically in calceeq.f90 and calpenman.f90. Reported as PSYCON in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
     - inputs:
                 * name: atmosphericPressure
                               ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** min : 500
                               ** max : 1100
                               ** default : 1000.0
                               ** unit : mbar
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: psychrometricConstant
                               ** description : psychrometric constant; STICS gamma
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : 0
                               ** max : 1
                               ** unit : mbar degC-1
                               ** uri : https://github.com/SticsRPacks
    """

    psychrometricConstant:float
    PSYCHROMETRIC_AT_REFERENCE_PRESSURE:float = 0.65
    REFERENCE_PRESSURE:float = 1000.0
    psychrometricConstant = PSYCHROMETRIC_AT_REFERENCE_PRESSURE * atmosphericPressure / REFERENCE_PRESSURE
    return psychrometricConstant
#%%CyML Model End%%

from ecrops.Printable import Printable
from ecrops.Step import Step


class PsychrometricConstant(Step):
    """Generated from Crop2ML ModelUnit PsychrometricConstant."""

    namespace = 'psychrometric_constant'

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
            'atmosphericPressure': {'Description': 'atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'Mandatory': 'False'},
        }

    def getinputslist(self):
        return {
        }

    def getoutputslist(self):
        return {
            'psychrometricConstant': {'Description': 'psychrometric constant; STICS gamma', 'Type': 'Number', 'UnitOfMeasure': 'mbar degC-1', 'StatusVariable': 'status.psychrometric_constant.outputs.psychrometricConstant'},
        }

    def setparameters(self, status):
        model = self._model(status)
        model.parameters.atmosphericPressure = status.allparameters.get('atmosphericPressure', 1000.0)
        return status

    def initialize(self, status):
        model = self._model(status)
        return status

    def integrate(self, status):
        # State transitions will be generated from explicit mapping rules.
        return status

    def runstep(self, status):
        model = self._model(status)
        model.outputs.psychrometricConstant = model_psychrometricconstant(model.parameters.atmosphericPressure)
        return status

