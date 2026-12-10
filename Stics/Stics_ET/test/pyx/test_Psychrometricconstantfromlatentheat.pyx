#'Test generation'

from psychrometricconstantfromlatentheat import *
from math import *
import numpy
 
 

def test_test1():
    params = psychrometricconstantfromlatentheat(
    latentHeat = 2.45,
     )
    psychrometricConstant_estimated = round(params, 4)
    psychrometricConstant_computed = 0.648
    assert (psychrometricConstant_estimated == psychrometricConstant_computed)

def test_test2():
    params = psychrometricconstantfromlatentheat(
    latentHeat = 2.49,
     )
    psychrometricConstant_estimated = round(params, 4)
    psychrometricConstant_computed = 0.637
    assert (psychrometricConstant_estimated == psychrometricConstant_computed)

def test_test3():
    params = psychrometricconstantfromlatentheat(
    latentHeat = 2.43,
     )
    psychrometricConstant_estimated = round(params, 4)
    psychrometricConstant_computed = 0.653
    assert (psychrometricConstant_estimated == psychrometricConstant_computed)

def test_test4():
    params = psychrometricconstantfromlatentheat(
    latentHeat = 2.60,
     )
    psychrometricConstant_estimated = round(params, 4)
    psychrometricConstant_computed = -1.0
    assert (psychrometricConstant_estimated == psychrometricConstant_computed)