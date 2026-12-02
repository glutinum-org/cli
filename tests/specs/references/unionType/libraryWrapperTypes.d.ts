export interface SerializedObject { [key: string]: Serialized }
export type Serialized = null | void | boolean | number | string | Boolean | Number | String | Date | RegExp | Serialized[] | SerializedObject;
