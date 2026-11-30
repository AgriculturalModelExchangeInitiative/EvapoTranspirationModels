
# -*- coding: latin-1 -*-
# This file has been generated at Mon Nov 30 18:49:38 2026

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
__alias__ = ['AMEIRefETplus']


__all__ = ['radiation_model_radiation', 'netradiation_model_netradiation', 'saturatedvaporpressure_model_saturatedvaporpressure', 'saturationvaporpressuredeficit_model_saturationvaporpressuredeficit', 'referenceevapotranspiration_model_referenceevapotranspiration', 'AMEIRefETplus']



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




AMEIRefETplus = CompositeNodeFactory(name='AMEIRefETplus',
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
                             elt_connections={  94313591255464: (2, 0, '__out__', 0),
   94313591255496: (2, 1, '__out__', 1),
   94313591255528: (2, 2, '__out__', 2),
   94313591255560: (2, 3, '__out__', 3),
   94313591255592: (2, 4, '__out__', 4),
   94313591255624: (2, 6, '__out__', 5),
   94313591255656: (2, 7, '__out__', 6),
   94313591255688: (2, 8, '__out__', 7),
   94313591255720: (6, 0, '__out__', 8),
   94313591255752: ('__in__', 0, 2, 0),
   94313591255784: ('__in__', 1, 2, 1),
   94313591255816: ('__in__', 2, 2, 2),
   94313591255848: ('__in__', 3, 2, 3),
   94313591255880: ('__in__', 4, 3, 1),
   94313591255912: ('__in__', 5, 3, 0),
   94313591255944: ('__in__', 6, 3, 3),
   94313591255976: ('__in__', 7, 3, 4),
   94313591256008: ('__in__', 6, 4, 0),
   94313591256040: ('__in__', 7, 4, 1),
   94313591256072: ('__in__', 8, 4, 2),
   94313591256104: ('__in__', 5, 6, 0),
   94313591256136: ('__in__', 9, 6, 1),
   94313591256168: ('__in__', 10, 6, 2),
   94313591256200: ('__in__', 11, 6, 3),
   94313591256232: ('__in__', 12, 6, 4),
   94313591256264: ('__in__', 13, 6, 6),
   94313591256296: (2, 4, 3, 2),
   94313591256328: (2, 5, 3, 5),
   94313591256360: (4, 0, 5, 0),
   94313591256392: (4, 1, 3, 6),
   94313591256424: (3, 0, 6, 5),
   94313591256456: (4, 1, 5, 1),
   94313591256488: (5, 0, 6, 7)},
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




