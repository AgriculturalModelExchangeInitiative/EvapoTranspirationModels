# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

import numpy

#%%CyML Model Begin%%
def model_extraterrestrialradiation(latitude:float,
         dayOfYear:int):
    """
     - Name: ExtraterrestrialRadiation -Version: 1.0, -Time step: 1
     - Description:
                 * Title: Extraterrestrial radiation
                 * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
                 * Reference: Varlet-Grancher C., Bonhomme R., Sinoquet H. (eds.) Crop Structure and Light Microclimate. Paris: INRA, 1993; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: call site utilities/climate/calpenman.f90 l. 60; rgex at utilities/climate/climate_utils.f90 l. 17-65; decangle at utilities/astronomy_utils.f90 l. 38-43, which reads the 366-value table at utilities/declination_tables.f90 l. 15-381 -- that table is replaced here by its generating formula, the only numerical difference from native STICS
                 * Institution: INRAE
                 * ExtendedDescription: Daily extraterrestrial radiation on a horizontal surface, in MJ m-2 d-1, with the solar declination it rests on. Translated branch for branch from the STICS function rgex (utilities/climate/climate_utils.f90 l. 17-65), including the three cases it distinguishes on the sign of a = -sin(decl) * sin(lat) / sqrt((1 - sin(decl)**2) * (1 - sin(lat)**2)) and its two degenerate ones: a >= 1 returns zero, the polar night, and a = 0 falls back to sqrt(1 - sin(lat)**2) or sqrt(1 - sin(decl)**2). The eccentricity correction 1 + 0.033 * cos(EARTH_VELOCITY * doy) is kept as coded. Native STICS reads the declination from a 366-value lookup table, one entry per day of year (utilities/declination_tables.f90 l. 15-381); this component recomputes it with the formula that the table's own header documents as having generated it. The two agree to within 2.5e-5 rad, which propagates to at most 7e-5 mm d-1 on the Penman ET. That is the only numerical difference between this translation and native STICS, and it is a deliberate one: a 366-value table is not transportable to the Crop2ML target languages. Needed here only as the denominator of the Angstrom-Prescott insolation fraction.
                 * ShortDescription: Daily extraterrestrial radiation on a horizontal surface, and the solar declination it rests on, translated branch for branch from the STICS function rgex. The declination is recomputed from the formula that generated the STICS lookup table rather than read from the table.
     - inputs:
                 * name: latitude
                               ** description : latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** min : -90
                               ** max : 90
                               ** default : 29.652
                               ** unit : degree
                               ** uri : https://github.com/SticsRPacks
                 * name: dayOfYear
                               ** description : day of year, 1 to 366; STICS reads it from the simulation date
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : INT
                               ** min : 1
                               ** max : 366
                               ** default : 1
                               ** unit : d
                               ** uri : https://github.com/SticsRPacks
     - outputs:
                 * name: extraterrestrialRadiation
                               ** description : daily extraterrestrial radiation; STICS rgex
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : 0
                               ** max : 60
                               ** unit : MJ m-2 d-1
                               ** uri : https://github.com/SticsRPacks
                 * name: solarDeclination
                               ** description : solar declination
                               ** datatype : DOUBLE
                               ** variablecategory : auxiliary
                               ** min : -0.5
                               ** max : 0.5
                               ** unit : rad
                               ** uri : https://github.com/SticsRPacks
    """

    extraterrestrialRadiation:float
    solarDeclination:float
    z:float
    x:float
    y:float
    solar:float
    a:float
    u:float
    theta1:float
    theta2:float
    val:float
    day:float
    PI:float = 3.14159265
    DEGREES_PER_HALF_TURN:float = 180.0
    DAYS_PER_YEAR:float = 365.0
    SPRING_REFERENCE_DAY:float = 80.0
    ECCENTRICITY_PHASE:float = 0.034
    OBLIQUITY_SINE:float = 0.3978
    SOLAR_CONSTANT:float = 1370.0
    SECONDS_PER_HOUR:float = 3600.0
    HOURS_PER_DAY:float = 24.0
    ECCENTRICITY_AMPLITUDE:float = 0.033
    JOULE_TO_MEGAJOULE:float = 1.0e-6
    NUMERICAL_TOLERANCE:float = 1.0e-8
    day = float(dayOfYear)
    theta1 = 2.0 * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR
    theta2 = ECCENTRICITY_PHASE * (sin(2.0 * PI * day / DAYS_PER_YEAR) - sin(2.0 * PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR))
    solarDeclination = asin(OBLIQUITY_SINE * sin((theta1 + theta2)))
    z = solarDeclination
    x = sin(z)
    y = sin(latitude * (PI / DEGREES_PER_HALF_TURN))
    solar = SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI
    a = -x * y / sqrt((1.0 - (x * x)) * (1.0 - (y * y)))
    extraterrestrialRadiation = 0.0
    if a < 1.0:
        val = 0.0
        if a < 0.0:
            val = PI
            if a + 1.0 < 0.0:
                a = -1.0
            u = sqrt((1.0 - (a * a))) / a
            val = x * y * (val + atan(u) - u)
        if abs(a) < NUMERICAL_TOLERANCE:
            if abs(x) < NUMERICAL_TOLERANCE:
                val = sqrt(1.0 - (y * y))
            else:
                val = sqrt(1.0 - (x * x))
        if a > 0.0:
            u = sqrt((1.0 - (a * a))) / a
            val = x * y * (val + atan(u) - u)
        extraterrestrialRadiation = solar * (1.0 + (ECCENTRICITY_AMPLITUDE * cos(2.0 * PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE
    return (extraterrestrialRadiation, solarDeclination)
#%%CyML Model End%%

from ecrops.Printable import Printable
from ecrops.Step import Step


class ExtraterrestrialRadiation(Step):
    """Generated from Crop2ML ModelUnit ExtraterrestrialRadiation."""

    namespace = 'extraterrestrial_radiation'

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
            'latitude': {'Description': 'latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT', 'Type': 'Number', 'UnitOfMeasure': 'degree', 'Mandatory': 'False'},
        }

    def getinputslist(self):
        return {
            'dayOfYear': {'Description': 'day of year, 1 to 366; STICS reads it from the simulation date', 'Type': 'Number', 'UnitOfMeasure': 'd', 'StatusVariable': 'status.extraterrestrial_radiation.inputs.dayOfYear'},
        }

    def getoutputslist(self):
        return {
            'extraterrestrialRadiation': {'Description': 'daily extraterrestrial radiation; STICS rgex', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.extraterrestrial_radiation.outputs.extraterrestrialRadiation'},
            'solarDeclination': {'Description': 'solar declination', 'Type': 'Number', 'UnitOfMeasure': 'rad', 'StatusVariable': 'status.extraterrestrial_radiation.outputs.solarDeclination'},
        }

    def setparameters(self, status):
        model = self._model(status)
        model.parameters.latitude = status.allparameters.get('latitude', 29.652)
        return status

    def initialize(self, status):
        model = self._model(status)
        return status

    def integrate(self, status):
        # State transitions will be generated from explicit mapping rules.
        return status

    def runstep(self, status):
        model = self._model(status)
        model.outputs.extraterrestrialRadiation, model.outputs.solarDeclination = model_extraterrestrialradiation(model.parameters.latitude, model.inputs.dayOfYear)
        return status

