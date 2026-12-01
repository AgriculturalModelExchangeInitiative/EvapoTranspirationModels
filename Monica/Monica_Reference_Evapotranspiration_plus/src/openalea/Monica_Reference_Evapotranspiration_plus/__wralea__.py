
# -*- coding: latin-1 -*-
# This file has been generated at Tue Dec  1 09:43:46 2026

from openalea.core import *


__name__ = 'amei.monica_evapotranspiration.ameirefetplus'

__editable__ = True
__version__ = '0.0.1'
__license__ = 'CECILL-C'
__authors__ = 'AMEI Consortium'
__institutes__ = ''
__description__ = 'CropML Model library.'
__url__ = 'http://crop2ml.org'
__icon__ = ''
__alias__ = ['AMEIRefETPlus']


__all__ = ['radiation_model_radiation', 'netradiation_model_netradiation', 'saturatedvaporpressure_model_saturatedvaporpressure', 'saturationvaporpressuredeficit_model_saturationvaporpressuredeficit', 'referenceevapotranspiration_model_referenceevapotranspiration', 'AMEIRefETPlus']



radiation_model_radiation = Factory(name='Radiation',
                authors='AMEI Consortium (wralea authors)',
                description='\n        ',
                category='Unclassified',
                nodemodule='radiation',
                nodeclass='model_radiation',
                inputs=[{'name': 'latitude', 'interface': IFloat(min=-90, max=90, step=1.000000), 'value': 0}, {'name': 'global_radiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 0}, {'name': 'julian_day', 'interface': IInt(min=1, max=366, step=1), 'value': 1}, {'name': 'sunshine_hours', 'interface': IFloat(min=0, max=24, step=1.000000), 'value': 0}],
                outputs=[{'name': 'declination', 'interface': IFloat(min=-23, max=23, step=1.000000)}, {'name': 'astronomic_daylength', 'interface': IFloat(min=0, max=24, step=1.000000)}, {'name': 'effective_daylength', 'interface': IFloat(min=0, max=24, step=1.000000)}, {'name': 'photoperiodic_daylength', 'interface': IFloat(min=0, max=24, step=1.000000)}, {'name': 'actual_global_radiation', 'interface': IFloat(min=0, max=16777216, step=1.000000)}, {'name': 'extraterrestrial_radiation', 'interface': IFloat(min=0, max=16777216, step=1.000000)}, {'name': 'clear_day_radiation', 'interface': IFloat(min=0, max=16777216, step=1.000000)}, {'name': 'overcast_day_radiation', 'interface': IFloat(min=0, max=16777216, step=1.000000)}, {'name': 'phot_act_radiation_mean', 'interface': IFloat(min=0, max=16777216, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




netradiation_model_netradiation = Factory(name='NetRadiation',
                authors='AMEI Consortium (wralea authors)',
                description='\n        ',
                category='Unclassified',
                nodemodule='netradiation',
                nodeclass='model_netradiation',
                inputs=[{'name': 'height_nn', 'interface': IFloat(min=-9999, max=9999, step=1.000000), 'value': 0}, {'name': 'reference_albedo', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0}, {'name': 'actual_global_radiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 0}, {'name': 'max_air_temperature', 'interface': IFloat(min=-100, max=100, step=1.000000), 'value': 0}, {'name': 'min_air_temperature', 'interface': IFloat(min=-100, max=100, step=1.000000), 'value': 0}, {'name': 'extraterrestrial_radiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 0}, {'name': 'vapor_pressure', 'interface': IFloat(min=0, max=16777216, step=1.000000), 'value': 0}],
                outputs=[{'name': 'net_radiation', 'interface': IFloat(min=0, max=16777216, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




saturatedvaporpressure_model_saturatedvaporpressure = Factory(name='SaturatedVaporPressure',
                authors='AMEI Consortium (wralea authors)',
                description='\n        ',
                category='Unclassified',
                nodemodule='saturatedvaporpressure',
                nodeclass='model_saturatedvaporpressure',
                inputs=[{'name': 'max_air_temperature', 'interface': IFloat(min=-100, max=100, step=1.000000), 'value': 0}, {'name': 'min_air_temperature', 'interface': IFloat(min=-100, max=100, step=1.000000), 'value': 0}, {'name': 'relative_humidity', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0}],
                outputs=[{'name': 'saturated_vapor_pressure', 'interface': IFloat(min=0, max=16777216, step=1.000000)}, {'name': 'vapor_pressure', 'interface': IFloat(min=0, max=16777216, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




saturationvaporpressuredeficit_model_saturationvaporpressuredeficit = Factory(name='SaturationVaporPressureDeficit',
                authors='AMEI Consortium (wralea authors)',
                description='\n        ',
                category='Unclassified',
                nodemodule='saturationvaporpressuredeficit',
                nodeclass='model_saturationvaporpressuredeficit',
                inputs=[{'name': 'saturated_vapor_pressure', 'interface': IFloat(min=0, max=16777216, step=1.000000), 'value': 0}, {'name': 'vapor_pressure', 'interface': IFloat(min=0, max=16777216, step=1.000000), 'value': 0}],
                outputs=[{'name': 'saturation_vapor_pressure_deficit', 'interface': IFloat(min=0, max=16777216, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




referenceevapotranspiration_model_referenceevapotranspiration = Factory(name='ReferenceEvapotranspiration',
                authors='AMEI Consortium (wralea authors)',
                description='\n            A method following Penman-Monteith as described by the FAO in Allen\n            RG, Pereira LS, Raes D, Smith M. (1998) Crop evapotranspiration.\n            Guidelines for computing crop water requirements. FAO Irrigation and\n            Drainage Paper 56, FAO, Roma\n        ',
                category='Unclassified',
                nodemodule='referenceevapotranspiration',
                nodeclass='model_referenceevapotranspiration',
                inputs=[{'name': 'height_nn', 'interface': IFloat(min=-9999, max=9999, step=1.000000), 'value': 0}, {'name': 'latent_heat_of_vaporization', 'interface': IFloat(min=0, max=10, step=1.000000), 'value': 0}, {'name': 'mean_air_temperature', 'interface': IFloat(min=-100, max=100, step=1.000000), 'value': 0}, {'name': 'wind_speed', 'interface': IFloat(min=0, max=9999, step=1.000000), 'value': 0}, {'name': 'wind_speed_height', 'interface': IFloat(min=0, max=9999, step=1.000000), 'value': 2}, {'name': 'net_radiation', 'interface': IFloat(min=0, max=16777216, step=1.000000), 'value': 0}, {'name': 'stomata_resistance', 'interface': IFloat(min=0, max=10000, step=1.000000), 'value': 100}, {'name': 'saturation_vapor_pressure_deficit', 'interface': IFloat(min=0, max=16777216, step=1.000000), 'value': 0}],
                outputs=[{'name': 'reference_evapotranspiration', 'interface': IFloat(min=0, max=16777216, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




AMEIRefETPlus = CompositeNodeFactory(name='AMEIRefETPlus',
                             description=('\n'
 '\n'
 '    AMEI ET MONICA reference evapotranspiration model including net '
 'radiation and VPD calculation\n'
 '    -Version: 1  -Time step: 1\n'
 '    Authors: Claas Nendel (transcription into Crop2ML by Michael '
 'Berg-Mohnicke)\n'
 '    Reference: None\n'
 '    Institution: ZALF e.V.\n'
 '    ExtendedDescription: None\n'
 '    ShortDescription: Calculates the MONICA reference evapotranspiration for '
 'AMEI ET exercise\n'),
                             category='',
                             doc='',
                             inputs=[  {'interface': IFloat(min=-90, max=90, step=1.000000), 'name': 'latitude'},
   {  'interface': IFloat(min=0, max=50, step=1.000000),
      'name': 'global_radiation'},
   {  'interface': IInt(min=1, max=366, step=1),
      'name': 'julian_day',
      'value': 1},
   {  'interface': IFloat(min=0, max=24, step=1.000000),
      'name': 'sunshine_hours'},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'reference_albedo'},
   {  'interface': IFloat(min=-9999, max=9999, step=1.000000),
      'name': 'height_nn'},
   {  'interface': IFloat(min=-100, max=100, step=1.000000),
      'name': 'max_air_temperature'},
   {  'interface': IFloat(min=-100, max=100, step=1.000000),
      'name': 'min_air_temperature'},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'relative_humidity'},
   {  'interface': IFloat(min=0, max=10, step=1.000000),
      'name': 'latent_heat_of_vaporization'},
   {  'interface': IFloat(min=-100, max=100, step=1.000000),
      'name': 'mean_air_temperature'},
   {'interface': IFloat(min=0, max=9999, step=1.000000), 'name': 'wind_speed'},
   {  'interface': IFloat(min=0, max=9999, step=1.000000),
      'name': 'wind_speed_height',
      'value': 2},
   {  'interface': IFloat(min=0, max=10000, step=1.000000),
      'name': 'stomata_resistance',
      'value': 100}],
                             outputs=[  {'interface': IFloat(min=-23, max=23, step=1.000000), 'name': 'declination'},
   {  'interface': IFloat(min=0, max=24, step=1.000000),
      'name': 'astronomic_daylength'},
   {  'interface': IFloat(min=0, max=24, step=1.000000),
      'name': 'effective_daylength'},
   {  'interface': IFloat(min=0, max=24, step=1.000000),
      'name': 'photoperiodic_daylength'},
   {  'interface': IFloat(min=0, max=16777216, step=1.000000),
      'name': 'actual_global_radiation'},
   {  'interface': IFloat(min=0, max=16777216, step=1.000000),
      'name': 'clear_day_radiation'},
   {  'interface': IFloat(min=0, max=16777216, step=1.000000),
      'name': 'overcast_day_radiation'},
   {  'interface': IFloat(min=0, max=16777216, step=1.000000),
      'name': 'phot_act_radiation_mean'},
   {  'interface': IFloat(min=0, max=16777216, step=1.000000),
      'name': 'reference_evapotranspiration'}],
                             elt_factory={  2: ('amei.monica_evapotranspiration.ameirefetplus', 'Radiation'),
   3: ('amei.monica_evapotranspiration.ameirefetplus', 'NetRadiation'),
   4: (  'amei.monica_evapotranspiration.ameirefetplus',
         'SaturatedVaporPressure'),
   5: (  'amei.monica_evapotranspiration.ameirefetplus',
         'SaturationVaporPressureDeficit'),
   6: (  'amei.monica_evapotranspiration.ameirefetplus',
         'ReferenceEvapotranspiration')},
                             elt_connections={  110660901241256: (2, 0, '__out__', 0),
   110660901241288: (2, 1, '__out__', 1),
   110660901241320: (2, 2, '__out__', 2),
   110660901241352: (2, 3, '__out__', 3),
   110660901241384: (2, 4, '__out__', 4),
   110660901241416: (2, 6, '__out__', 5),
   110660901241448: (2, 7, '__out__', 6),
   110660901241480: (2, 8, '__out__', 7),
   110660901241512: (6, 0, '__out__', 8),
   110660901241544: ('__in__', 0, 2, 0),
   110660901241576: ('__in__', 1, 2, 1),
   110660901241608: ('__in__', 2, 2, 2),
   110660901241640: ('__in__', 3, 2, 3),
   110660901241672: ('__in__', 4, 3, 1),
   110660901241704: ('__in__', 5, 3, 0),
   110660901241736: ('__in__', 6, 3, 3),
   110660901241768: ('__in__', 7, 3, 4),
   110660901241800: ('__in__', 6, 4, 0),
   110660901241832: ('__in__', 7, 4, 1),
   110660901241864: ('__in__', 8, 4, 2),
   110660901241896: ('__in__', 5, 6, 0),
   110660901241928: ('__in__', 9, 6, 1),
   110660901241960: ('__in__', 10, 6, 2),
   110660901241992: ('__in__', 11, 6, 3),
   110660901242024: ('__in__', 12, 6, 4),
   110660901242056: ('__in__', 13, 6, 6),
   110660901242088: (2, 4, 3, 2),
   110660901242120: (2, 5, 3, 5),
   110660901242152: (4, 0, 5, 0),
   110660901242184: (4, 1, 3, 6),
   110660901242216: (3, 0, 6, 5),
   110660901242248: (4, 1, 5, 1),
   110660901242280: (5, 0, 6, 7)},
                             elt_data={  2: {  'block': False,
         'caption': 'Radiation',
         'delay': 0,
         'hide': True,
         'id': 2,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -150,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   3: {  'block': False,
         'caption': 'NetRadiation',
         'delay': 0,
         'hide': True,
         'id': 3,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 0.0,
         'posy': 250.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   4: {  'block': False,
         'caption': 'SaturatedVaporPressure',
         'delay': 0,
         'hide': True,
         'id': 4,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 50.0,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   5: {  'block': False,
         'caption': 'SaturationVaporPressureDeficit',
         'delay': 0,
         'hide': True,
         'id': 5,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 100.0,
         'posy': 250.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   6: {  'block': False,
         'caption': 'ReferenceEvapotranspiration',
         'delay': 0,
         'hide': True,
         'id': 6,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 150.0,
         'posy': 125.0,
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
                             elt_value={2: [], 3: [], 4: [], 5: [], 6: [], '__in__': [], '__out__': []},
                             elt_ad_hoc={  2: {'position': [-150, 125.0], 'userColor': None, 'useUserColor': True},
   3: {'position': [0.0, 250.0], 'userColor': None, 'useUserColor': True},
   4: {'position': [50.0, 125.0], 'userColor': None, 'useUserColor': True},
   5: {'position': [100.0, 250.0], 'userColor': None, 'useUserColor': True},
   6: {'position': [150.0, 125.0], 'userColor': None, 'useUserColor': True},
   '__in__': {'position': [250.0, 0], 'userColor': None, 'useUserColor': True},
   '__out__': {'position': [250.0, 500], 'userColor': None, 'useUserColor': True}},
                             lazy=True,
                             eval_algo=None,
                             )




