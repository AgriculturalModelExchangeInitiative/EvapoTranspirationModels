#'Test generation'

from latentheatofvaporization import *
from math import *
import numpy
 
 

def test_test1():
    params = latentheatofvaporization(
    prescribeLatentHeat = false,
    latentHeatPrescribed = 2.45,
    meanTemperature = 15.0,
     )
    latentHeat_estimated = round(params, 4)
    latentHeat_computed = 2.4655
    assert (latentHeat_estimated == latentHeat_computed)

def test_test2():
    params = latentheatofvaporization(
    prescribeLatentHeat = false,
    latentHeatPrescribed = 2.45,
    meanTemperature = 30.0,
     )
    latentHeat_estimated = round(params, 4)
    latentHeat_computed = 2.4301
    assert (latentHeat_estimated == latentHeat_computed)

def test_test1():
    params = latentheatofvaporization(
    prescribeLatentHeat = true,
    latentHeatPrescribed = 2.45,
    meanTemperature = 15.0,
     )
    latentHeat_estimated = round(params, 4)
    latentHeat_computed = 2.45
    assert (latentHeat_estimated == latentHeat_computed)

def test_test2():
    params = latentheatofvaporization(
    prescribeLatentHeat = true,
    latentHeatPrescribed = 2.45,
    meanTemperature = 30.0,
     )
    latentHeat_estimated = round(params, 4)
    latentHeat_computed = 2.45
    assert (latentHeat_estimated == latentHeat_computed)