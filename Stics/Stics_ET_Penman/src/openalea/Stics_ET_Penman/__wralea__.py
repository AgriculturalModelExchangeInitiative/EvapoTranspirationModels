
# -*- coding: latin-1 -*-
# This file has been generated at Tue Dec  8 14:04:22 2026

from openalea.core import *


__name__ = 'amei.stics.et.penman'

__editable__ = True
__version__ = '0.0.1'
__license__ = 'CECILL-C'
__authors__ = 'AMEI Consortium'
__institutes__ = ''
__description__ = 'CropML Model library.'
__url__ = 'http://crop2ml.org'
__icon__ = ''
__alias__ = ['SticsPenman']


__all__ = ['psychrometricconstant_model_psychrometricconstant', 'slopesaturationvapourpressure_model_slopesaturationvapourpressure', 'saturationvapourpressuredeficit_model_saturationvapourpressuredeficit', 'latentheatofvaporization_model_latentheatofvaporization', 'extraterrestrialradiation_model_extraterrestrialradiation', 'insolationfraction_model_insolationfraction', 'netradiation_model_netradiation', 'penmanpotentialet_model_penmanpotentialet', 'SticsPenman']



psychrometricconstant_model_psychrometricconstant = Factory(name='PsychrometricConstant',
                authors='AMEI Consortium (wralea authors)',
                description='Psychrometric constant gamma = 0.65 * P_patm / 1000, in mbar degC-1, written with those literal coefficients in two places in STICS, utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52, so the Penman and the Priestley-Taylor paths share it exactly. The 0.65 lumps the specific heat of air, the ratio of molecular weights of water vapour and dry air, and the latent heat of vaporisation at a fixed reference value; it is therefore not recomputed when the latent heat is made to vary, which is a known internal inconsistency of the formulation and not something this translation corrects. The pressure is a STICS station parameter, constant over a simulation, so this output is constant too. Reported as PSYCON in the AgMIP ET2 protocol, which asks for kPa degC-1: divide by 10.',
                category='Unclassified',
                nodemodule='psychrometricconstant',
                nodeclass='model_psychrometricconstant',
                inputs=[{'name': 'atmosphericPressure', 'interface': IFloat(min=500, max=1100, step=1.000000), 'value': 1000.0}],
                outputs=[{'name': 'psychrometricConstant', 'interface': IFloat(min=0, max=1, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




slopesaturationvapourpressure_model_slopesaturationvapourpressure = Factory(name='SlopeSaturationVapourPressure',
                authors='AMEI Consortium (wralea authors)',
                description='Slope of the saturation vapour pressure curve, in mbar degC-1. STICS does not differentiate its saturation vapour pressure function analytically: it takes the centred finite difference delt = tvar(T + 0.5) - tvar(T - 0.5) over one degree, identically in utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54. The underlying tvar (utilities/climate/climate_utils.f90 l. 71-76) is the Alt (1978) INRA empirical form e_sat(T) = 6.1070 * (1 + sqrt(2) * sin(rad(T / 3)))**8.827, not Magnus or Tetens, so both the slope and its temperature dependence differ slightly from the FAO-56 expression that most other AgMIP ET2 platforms use. The one-degree difference quotient is itself a small approximation of the derivative, second order in the step, and is reproduced here as coded rather than improved. Reported as SLOPE in the protocol, which asks for kPa degC-1: divide by 10.',
                category='Unclassified',
                nodemodule='slopesaturationvapourpressure',
                nodeclass='model_slopesaturationvapourpressure',
                inputs=[{'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}],
                outputs=[{'name': 'slopeVapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




saturationvapourpressuredeficit_model_saturationvapourpressuredeficit = Factory(name='SaturationVapourPressureDeficit',
                authors='AMEI Consortium (wralea authors)',
                description='Saturation vapour pressure deficit of the air, in mbar, from the STICS function get_dsat (utilities/climate/climate_utils.f90 l. 111-115): dsat = max(0, e_sat(T) - e_a), where e_sat is the same Alt (1978) tvar used for the slope and e_a is the measured vapour pressure. Two consequences matter for the AgMIP ET2 comparison. First, the deficit is computed at the mean daily temperature, not as the FAO-56 average of the deficits at Tmax and Tmin, which biases it low whenever the diurnal range is wide. Second, the floor at zero is active on saturated days and makes the aerodynamic term of the Penman formula vanish rather than go negative. The saturation vapour pressure is also returned, so a caller can recover the deficit convention it needs. Reported as VPD in the protocol, which asks for kPa: divide by 10.',
                category='Unclassified',
                nodemodule='saturationvapourpressuredeficit',
                nodeclass='model_saturationvapourpressuredeficit',
                inputs=[{'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}, {'name': 'vapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 10.0}],
                outputs=[{'name': 'saturationDeficit', 'interface': IFloat(min=0, max=100, step=1.000000)}, {'name': 'saturationVapourPressure', 'interface': IFloat(min=0, max=200, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




latentheatofvaporization_model_latentheatofvaporization = Factory(name='LatentHeatOfVaporization',
                authors='AMEI Consortium (wralea authors)',
                description='Latent heat of vaporisation of water, in MJ kg-1. STICS computes it as the linear function of air temperature L = (2500840 - 2358.6 * T) * 1e-6 (utilities/climate/calpenman.f90 l. 58), so it is not a parameter there and cannot be set from an input file. The AgMIP ET2 sensitivity analysis nevertheless asks for lambda to be held at 2.45, 2.49 and 2.43 MJ kg-1, so this component exposes a boolean prescribeLatentHeat together with latentHeatPrescribed. The default is false, which reproduces native STICS exactly; a caller that wants a prescribed lambda must say so explicitly, and no lambda level is silently substituted. Note that overriding lambda here does not propagate to the psychrometric constant, which carries its own lumped latent heat in the literal 0.65, nor to the Priestley-Taylor net radiation, which divides by a hard-coded 2.5 MJ kg-1.',
                category='Unclassified',
                nodemodule='latentheatofvaporization',
                nodeclass='model_latentheatofvaporization',
                inputs=[{'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}, {'name': 'prescribeLatentHeat', 'interface': IBool, 'value': 'False'}, {'name': 'latentHeatPrescribed', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.45}],
                outputs=[{'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




extraterrestrialradiation_model_extraterrestrialradiation = Factory(name='ExtraterrestrialRadiation',
                authors='AMEI Consortium (wralea authors)',
                description="Daily extraterrestrial radiation on a horizontal surface, in MJ m-2 d-1, with the solar declination it rests on. Translated branch for branch from the STICS function rgex (utilities/climate/climate_utils.f90 l. 17-65), including the three cases it distinguishes on the sign of a = -sin(decl) * sin(lat) / sqrt((1 - sin(decl)**2) * (1 - sin(lat)**2)) and its two degenerate ones: a >= 1 returns zero, the polar night, and a = 0 falls back to sqrt(1 - sin(lat)**2) or sqrt(1 - sin(decl)**2). The eccentricity correction 1 + 0.033 * cos(EARTH_VELOCITY * doy) is kept as coded. Native STICS reads the declination from a 366-value lookup table, one entry per day of year (utilities/declination_tables.f90 l. 15-381); this component recomputes it with the formula that the table's own header documents as having generated it. The two agree to within 2.5e-5 rad, which propagates to at most 7e-5 mm d-1 on the Penman ET. That is the only numerical difference between this translation and native STICS, and it is a deliberate one: a 366-value table is not transportable to the Crop2ML target languages. Needed here only as the denominator of the Angstrom-Prescott insolation fraction.",
                category='Unclassified',
                nodemodule='extraterrestrialradiation',
                nodeclass='model_extraterrestrialradiation',
                inputs=[{'name': 'latitude', 'interface': IFloat(min=-90, max=90, step=1.000000), 'value': 29.652}, {'name': 'dayOfYear', 'interface': IInt(min=1, max=366, step=1), 'value': 1}],
                outputs=[{'name': 'extraterrestrialRadiation', 'interface': IFloat(min=0, max=60, step=1.000000)}, {'name': 'solarDeclination', 'interface': IFloat(min=0, max=0, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




insolationfraction_model_insolationfraction = Factory(name='InsolationFraction',
                authors='AMEI Consortium (wralea authors)',
                description='Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET.',
                category='Unclassified',
                nodemodule='insolationfraction',
                nodeclass='model_insolationfraction',
                inputs=[{'name': 'globalRadiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 10.0}, {'name': 'extraterrestrialRadiation', 'interface': IFloat(min=0, max=60, step=1.000000), 'value': 20.199}, {'name': 'angstromA', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.18}, {'name': 'angstromB', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.62}],
                outputs=[{'name': 'insolationFraction', 'interface': IFloat(min=0, max=1, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




netradiation_model_netradiation = Factory(name='NetRadiation',
                authors='AMEI Consortium (wralea authors)',
                description='Net radiation available to the surface, in MJ m-2 d-1, as STICS computes it in the Penman path (utilities/climate/calpenman.f90 l. 63-64). The net longwave loss follows Brunt, Rglo = 4.9e-9 * (T + 273.16)**4 * (0.1 + 0.9 * fracinsol) * (0.56 - 0.08 * sqrt(e_a)), and is subtracted from the absorbed shortwave (1 - albedo) * Rg. It therefore depends on temperature, on air humidity and on cloudiness, which is the essential structural difference from the Priestley-Taylor path of the same model, where the longwave loss is a constant. STICS hard-codes the albedo at 0.2 in this subroutine; it is exposed here as an input so that the AgMIP ET2 sensitivity analysis can set the ALBEDO levels 0.12, 0.19 and 0.23, with 0.2 as the default that reproduces STICS. Both the net radiation and the net longwave loss are returned, the latter for diagnosis. Reported as NETRAD in the protocol, in the same unit.',
                category='Unclassified',
                nodemodule='netradiation',
                nodeclass='model_netradiation',
                inputs=[{'name': 'globalRadiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 10.0}, {'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}, {'name': 'vapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 10.0}, {'name': 'insolationFraction', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.5082}, {'name': 'albedo', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.2}],
                outputs=[{'name': 'netLongwaveRadiation', 'interface': IFloat(min=0, max=30, step=1.000000)}, {'name': 'netRadiation', 'interface': IFloat(min=-20, max=40, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




penmanpotentialet_model_penmanpotentialet = Factory(name='PenmanPotentialET',
                authors='AMEI Consortium (wralea authors)',
                description='Potential evapotranspiration after Penman (1948), in mm d-1, as the sum of a radiative and an aerodynamic term weighted by delt / (delt + gamma), then floored at zero (utilities/climate/calpenman.f90 l. 71 and l. 73). STICS keeps the classical Penman wind function 0.26 * (1 + 0.54 * u2) of the 1948 paper rather than the FAO-56 form 900 / (T + 273) * u2, and introduces no surface resistance: this is a potential evaporative demand, not a reference-crop ET0, and neither plant height, nor LAI, nor canopy resistance enters it. STICS names the result etpp and documents it as Potential evapotranspiration as given by Penman formula. The wind speed is used at whatever height it was measured; STICS applies no logarithmic height correction in this path, although the variable it reads is named tvent2m. The floor at zero is reached on cold overcast days when the Brunt longwave loss exceeds the absorbed shortwave. ALPHA does not appear in this formulation, so the three protocol ALPHA levels give identical results for this module. AgMIP ET2 module code STPXXX.',
                category='Unclassified',
                nodemodule='penmanpotentialet',
                nodeclass='model_penmanpotentialet',
                inputs=[{'name': 'netRadiation', 'interface': IFloat(min=-20, max=40, step=1.000000), 'value': 2.2186}, {'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.4655}, {'name': 'slopeVapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 1.0975}, {'name': 'psychrometricConstant', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.65}, {'name': 'saturationDeficit', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 7.0375}, {'name': 'windSpeed', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 2.0}],
                outputs=[{'name': 'potentialEvapotranspiration', 'interface': IFloat(min=0, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




SticsPenman = CompositeNodeFactory(name='SticsPenman',
                             description=('\n'
 '\n'
 '    STICS Penman potential evapotranspiration\n'
 '    -Version: 1.0  -Time step: 1\n'
 '    Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)\n'
 '    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS '
 'source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to '
 'stics/src/: utilities/climate/calpenman.f90 l. 16-77 (the whole subroutine); '
 'call site initializations/iniclim.f90 l. 521, with tvent2m set at l. 324\n'
 '    Institution: INRAE\n'
 '    ExtendedDescription: Potential evapotranspiration after Penman (1948) as '
 'implemented in STICS (station parameter P_codeetp = 2), with Brunt-type net '
 'longwave radiation. AgMIP Wheat ET study 2 module code STPXXX. This is a '
 'potential ET, not a reference-crop ET0: no plant height, LAI or canopy '
 'resistance enters it. Twelve inputs: dayOfYear, meanTemperature (degC), '
 'vapourPressure (mbar), globalRadiation (MJ m-2 d-1) and windSpeed (m s-1) '
 'daily; latitude (degree), atmosphericPressure (mbar), albedo, angstromA, '
 'angstromB, prescribeLatentHeat and latentHeatPrescribed (MJ kg-1) as '
 'parameters. The wind speed is used as given, at whatever height it was '
 'measured; STICS applies no height correction in this path. Eleven outputs, '
 'returned in call-chain order, with potentialEvapotranspiration (mm d-1) '
 'LAST, not first: psychrometricConstant, slopeVapourPressure, '
 'saturationDeficit, saturationVapourPressure, latentHeat, '
 'extraterrestrialRadiation, solarDeclination, insolationFraction, '
 'netLongwaveRadiation, netRadiation, potentialEvapotranspiration. Call with '
 'keyword arguments, or read the order from the OutputLink elements of this '
 'composition.\n'
 '    ShortDescription: Computes the STICS Penman potential evapotranspiration '
 'from daily weather, for the AgMIP Wheat ET2 exercise.\n'),
                             category='',
                             doc='',
                             inputs=[  {  'interface': IFloat(min=500, max=1100, step=1.000000),
      'name': 'atmosphericPressure',
      'value': 1000.0},
   {  'interface': IFloat(min=-50, max=60, step=1.000000),
      'name': 'meanTemperature',
      'value': 15.0},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'vapourPressure',
      'value': 10.0},
   {'interface': IBool, 'name': 'prescribeLatentHeat', 'value': 'False'},
   {  'interface': IFloat(min=2, max=3, step=1.000000),
      'name': 'latentHeatPrescribed',
      'value': 2.45},
   {  'interface': IFloat(min=-90, max=90, step=1.000000),
      'name': 'latitude',
      'value': 29.652},
   {'interface': IInt(min=1, max=366, step=1), 'name': 'dayOfYear', 'value': 1},
   {  'interface': IFloat(min=0, max=50, step=1.000000),
      'name': 'globalRadiation',
      'value': 10.0},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'angstromA',
      'value': 0.18},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'angstromB',
      'value': 0.62},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'albedo',
      'value': 0.2},
   {  'interface': IFloat(min=0, max=50, step=1.000000),
      'name': 'windSpeed',
      'value': 2.0}],
                             outputs=[  {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'psychrometricConstant'},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'slopeVapourPressure'},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'saturationDeficit'},
   {  'interface': IFloat(min=0, max=200, step=1.000000),
      'name': 'saturationVapourPressure'},
   {'interface': IFloat(min=2, max=3, step=1.000000), 'name': 'latentHeat'},
   {  'interface': IFloat(min=0, max=60, step=1.000000),
      'name': 'extraterrestrialRadiation'},
   {  'interface': IFloat(min=0, max=0, step=1.000000),
      'name': 'solarDeclination'},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'insolationFraction'},
   {  'interface': IFloat(min=0, max=30, step=1.000000),
      'name': 'netLongwaveRadiation'},
   {  'interface': IFloat(min=-20, max=40, step=1.000000),
      'name': 'netRadiation'},
   {  'interface': IFloat(min=0, max=30, step=1.000000),
      'name': 'potentialEvapotranspiration'}],
                             elt_factory={  2: ('amei.stics.et.penman', 'PsychrometricConstant'),
   3: ('amei.stics.et.penman', 'SlopeSaturationVapourPressure'),
   4: ('amei.stics.et.penman', 'SaturationVapourPressureDeficit'),
   5: ('amei.stics.et.penman', 'LatentHeatOfVaporization'),
   6: ('amei.stics.et.penman', 'ExtraterrestrialRadiation'),
   7: ('amei.stics.et.penman', 'InsolationFraction'),
   8: ('amei.stics.et.penman', 'NetRadiation'),
   9: ('amei.stics.et.penman', 'PenmanPotentialET')},
                             elt_connections={  101527318709480: (2, 0, '__out__', 0),
   101527318709512: (3, 0, '__out__', 1),
   101527318709544: (4, 0, '__out__', 2),
   101527318709576: (4, 1, '__out__', 3),
   101527318709608: (5, 0, '__out__', 4),
   101527318709640: (6, 0, '__out__', 5),
   101527318709672: (6, 1, '__out__', 6),
   101527318709704: (7, 0, '__out__', 7),
   101527318709736: (8, 0, '__out__', 8),
   101527318709768: (8, 1, '__out__', 9),
   101527318709800: (9, 0, '__out__', 10),
   101527318709832: ('__in__', 0, 2, 0),
   101527318709864: ('__in__', 1, 3, 0),
   101527318709896: ('__in__', 1, 4, 0),
   101527318709928: ('__in__', 2, 4, 1),
   101527318709960: ('__in__', 1, 5, 0),
   101527318709992: ('__in__', 3, 5, 1),
   101527318710024: ('__in__', 4, 5, 2),
   101527318710056: ('__in__', 5, 6, 0),
   101527318710088: ('__in__', 6, 6, 1),
   101527318710120: ('__in__', 7, 7, 0),
   101527318710152: ('__in__', 8, 7, 2),
   101527318710184: ('__in__', 9, 7, 3),
   101527318710216: ('__in__', 7, 8, 0),
   101527318710248: ('__in__', 1, 8, 1),
   101527318710280: ('__in__', 2, 8, 2),
   101527318710312: ('__in__', 10, 8, 4),
   101527318710344: ('__in__', 11, 9, 5),
   101527318710376: (2, 0, 9, 3),
   101527318710408: (3, 0, 9, 2),
   101527318710440: (4, 0, 9, 4),
   101527318710472: (5, 0, 9, 1),
   101527318710504: (6, 0, 7, 1),
   101527318710536: (7, 0, 8, 3),
   101527318710568: (8, 1, 9, 0)},
                             elt_data={  2: {  'block': False,
         'caption': 'PsychrometricConstant',
         'delay': 0,
         'hide': True,
         'id': 2,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -102,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   3: {  'block': False,
         'caption': 'SlopeSaturationVapourPressure',
         'delay': 0,
         'hide': True,
         'id': 3,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -72.58823529411765,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   4: {  'block': False,
         'caption': 'SaturationVapourPressureDeficit',
         'delay': 0,
         'hide': True,
         'id': 4,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -43.176470588235304,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   5: {  'block': False,
         'caption': 'LatentHeatOfVaporization',
         'delay': 0,
         'hide': True,
         'id': 5,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -13.764705882352953,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   6: {  'block': False,
         'caption': 'ExtraterrestrialRadiation',
         'delay': 0,
         'hide': True,
         'id': 6,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 15.647058823529399,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   7: {  'block': False,
         'caption': 'InsolationFraction',
         'delay': 0,
         'hide': True,
         'id': 7,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 45.058823529411754,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   8: {  'block': False,
         'caption': 'NetRadiation',
         'delay': 0,
         'hide': True,
         'id': 8,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 74.4705882352941,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   9: {  'block': False,
         'caption': 'PenmanPotentialET',
         'delay': 0,
         'hide': True,
         'id': 9,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 103.88235294117645,
         'posy': 100.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   '__in__': {  'block': False,
                'caption': 'In',
                'delay': 0,
                'hide': True,
                'id': 0,
                'lazy': True,
                'port_hide_changed': set(),
                'posx': 250.0,
                'posy': 0,
                'priority': 0,
                'use_user_color': True,
                'user_application': None,
                'user_color': None},
   '__out__': {  'block': False,
                 'caption': 'Out',
                 'delay': 0,
                 'hide': True,
                 'id': 1,
                 'lazy': True,
                 'port_hide_changed': set(),
                 'posx': 250.0,
                 'posy': 500,
                 'priority': 0,
                 'use_user_color': True,
                 'user_application': None,
                 'user_color': None}},
                             elt_value={  2: [],
   3: [],
   4: [],
   5: [],
   6: [],
   7: [],
   8: [],
   9: [],
   '__in__': [],
   '__out__': []},
                             elt_ad_hoc={  2: {'position': [-102, 100.0], 'userColor': None, 'useUserColor': True},
   3: {'position': [-72.58823529411765, 100.0], 'userColor': None, 'useUserColor': True},
   4: {'position': [-43.176470588235304, 100.0], 'userColor': None, 'useUserColor': True},
   5: {'position': [-13.764705882352953, 100.0], 'userColor': None, 'useUserColor': True},
   6: {'position': [15.647058823529399, 100.0], 'userColor': None, 'useUserColor': True},
   7: {'position': [45.058823529411754, 100.0], 'userColor': None, 'useUserColor': True},
   8: {'position': [74.4705882352941, 100.0], 'userColor': None, 'useUserColor': True},
   9: {'position': [103.88235294117645, 100.0], 'userColor': None, 'useUserColor': True},
   '__in__': {'position': [250.0, 0], 'userColor': None, 'useUserColor': True},
   '__out__': {'position': [250.0, 500], 'userColor': None, 'useUserColor': True}},
                             lazy=True,
                             eval_algo=None,
                             )




