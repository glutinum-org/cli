/// <reference types="node" />

import type { Stats, SystemError, NestedSystemError } from "fs";

export interface Labelled {
    label: string;
}

export type DrawableSVGGeometry = SVGGeometryElement & {
    setAttribute(name: "draw", value: string): void;
    draw: string;
};

export type LabelledStats = Stats & Labelled;

export type LabelledError = SystemError & Labelled;

export type LabelledNestedError = NestedSystemError & Labelled;

export type StatsListener = Stats & EventListener;
