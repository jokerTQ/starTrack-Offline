"""Minimal Android binary XML (AXML) reader/writer used by merge_into_client_apk.py.

Only what AndroidManifest.xml needs: string pool, resource-id map, and the handful of
XML node chunk types (start/end namespace, start/end element, cdata).  Text, attributes
and their typed values are preserved; new elements can be appended programmatically.
"""
import struct

RES_STRING_POOL_TYPE = 0x0001
RES_XML_TYPE = 0x0003
RES_XML_START_NAMESPACE_TYPE = 0x0100
RES_XML_END_NAMESPACE_TYPE = 0x0101
RES_XML_START_ELEMENT_TYPE = 0x0102
RES_XML_END_ELEMENT_TYPE = 0x0103
RES_XML_CDATA_TYPE = 0x0104
RES_XML_RESOURCE_MAP_TYPE = 0x0180

NO_INDEX = 0xFFFFFFFF

TYPE_STRING = 0x03
TYPE_INT_DEC = 0x10
TYPE_INT_HEX = 0x11
TYPE_INT_BOOLEAN = 0x12


class Attr:
    __slots__ = ("ns", "name", "raw", "data_type", "data")

    def __init__(self, ns, name, raw, data_type, data):
        self.ns = ns          # string index or NO_INDEX
        self.name = name      # string index
        self.raw = raw        # string index or NO_INDEX
        self.data_type = data_type
        self.data = data      # string index when TYPE_STRING else int

    def copy(self):
        return Attr(self.ns, self.name, self.raw, self.data_type, self.data)


class Node:
    """kind: 'start_ns' | 'end_ns' | 'start' | 'end' | 'cdata'"""

    __slots__ = ("kind", "line", "comment", "ns", "name", "attrs", "text")

    def __init__(self, kind, line=0, comment=NO_INDEX, ns=NO_INDEX, name=NO_INDEX, attrs=None, text=None):
        self.kind = kind
        self.line = line
        self.comment = comment
        self.ns = ns
        self.name = name
        self.attrs = attrs if attrs is not None else []
        self.text = text

    def copy(self):
        return Node(self.kind, self.line, self.comment, self.ns, self.name,
                    [a.copy() for a in self.attrs], self.text)


class Axml:
    def __init__(self):
        self.utf8 = False
        self.strings = []
        self.resmap = []       # resource ids, index aligned with strings
        self.nodes = []

    # ---- string pool helpers ----
    def str_index(self, s, res_id=None, add=True):
        try:
            idx = self.strings.index(s)
        except ValueError:
            if not add:
                return NO_INDEX
            idx = len(self.strings)
            self.strings.append(s)
        if res_id is not None:
            if len(self.resmap) <= idx:
                self.resmap.extend([0] * (idx + 1 - len(self.resmap)))
            if self.resmap[idx] == 0:
                self.resmap[idx] = res_id
        return idx

    def s(self, idx):
        if idx == NO_INDEX or idx >= len(self.strings):
            return None
        return self.strings[idx]

    def res_id_of_attr(self, name_idx):
        if name_idx < len(self.resmap):
            return self.resmap[name_idx]
        return 0


# ----------------------------------------------------------------------------------------------
# parsing
# ----------------------------------------------------------------------------------------------

def _decode_utf8(data, off):
    """Return (string, next_offset) for a UTF-8 pool entry."""
    # char length (1 or 2 bytes)
    l = data[off]
    off += 1
    if l & 0x80:
        l = ((l & 0x7F) << 8) | data[off]
        off += 1
    # byte length
    bl = data[off]
    off += 1
    if bl & 0x80:
        bl = ((bl & 0x7F) << 8) | data[off]
        off += 1
    s = data[off:off + bl].decode("utf-8", errors="surrogatepass")
    return s, off + bl + 1  # trailing NUL


def _decode_utf16(data, off):
    l = struct.unpack_from("<H", data, off)[0]
    off += 2
    if l & 0x8000:
        l = ((l & 0x7FFF) << 16) | struct.unpack_from("<H", data, off)[0]
        off += 2
    s = data[off:off + l * 2].decode("utf-16-le", errors="surrogatepass")
    return s, off + l * 2 + 2


def parse(buf):
    buf = bytes(buf)
    ax = Axml()
    ctype, hsize, csize = struct.unpack_from("<HHI", buf, 0)
    if ctype != RES_XML_TYPE:
        raise ValueError("not an AXML document")
    off = hsize
    while off < len(buf):
        ctype, hsize, csize = struct.unpack_from("<HHI", buf, off)
        if csize == 0:
            break
        chunk = buf[off:off + csize]
        if ctype == RES_STRING_POOL_TYPE:
            sc, stc, flags, strings_start, styles_start = struct.unpack_from("<IIIII", chunk, 8)
            ax.utf8 = bool(flags & 0x100)
            str_offsets = struct.unpack_from("<%dI" % sc, chunk, 28)
            strs = []
            for so in str_offsets:
                p = strings_start + so
                if ax.utf8:
                    s, _ = _decode_utf8(chunk, p)
                else:
                    s, _ = _decode_utf16(chunk, p)
                strs.append(s)
            ax.strings = strs
        elif ctype == RES_XML_RESOURCE_MAP_TYPE:
            n = (csize - hsize) // 4
            ax.resmap = list(struct.unpack_from("<%dI" % n, chunk, hsize))
        elif ctype == RES_XML_START_ELEMENT_TYPE:
            line, comment = struct.unpack_from("<II", chunk, 8)
            ns, name, attr_start, attr_size, attr_count, id_index, cls_index, style_index = \
                struct.unpack_from("<IIHHHHHH", chunk, 16)
            attrs = []
            base = 16 + attr_start
            for i in range(attr_count):
                p = base + i * attr_size
                ans, aname, raw = struct.unpack_from("<III", chunk, p)
                vsize, res0, dtype, data = struct.unpack_from("<HBBI", chunk, p + 12)
                attrs.append(Attr(ans, aname, raw, dtype, data))
            ax.nodes.append(Node("start", line, comment, ns, name, attrs))
        elif ctype == RES_XML_END_ELEMENT_TYPE:
            line, comment = struct.unpack_from("<II", chunk, 8)
            ns, name = struct.unpack_from("<II", chunk, 16)
            ax.nodes.append(Node("end", line, comment, ns, name))
        elif ctype == RES_XML_START_NAMESPACE_TYPE:
            line, comment = struct.unpack_from("<II", chunk, 8)
            prefix, uri = struct.unpack_from("<II", chunk, 16)
            ax.nodes.append(Node("start_ns", line, comment, uri, prefix))
        elif ctype == RES_XML_END_NAMESPACE_TYPE:
            line, comment = struct.unpack_from("<II", chunk, 8)
            prefix, uri = struct.unpack_from("<II", chunk, 16)
            ax.nodes.append(Node("end_ns", line, comment, uri, prefix))
        elif ctype == RES_XML_CDATA_TYPE:
            line, comment = struct.unpack_from("<II", chunk, 8)
            text, = struct.unpack_from("<I", chunk, 16)
            ax.nodes.append(Node("cdata", line, comment, NO_INDEX, NO_INDEX, None, text))
        # other chunk types (e.g. unknown) are ignored
        off += csize
    return ax


# ----------------------------------------------------------------------------------------------
# serialization
# ----------------------------------------------------------------------------------------------

def _encode_len_u16(n):
    if n > 0x7FFF:
        return struct.pack("<H", (n >> 16) | 0x8000) + struct.pack("<H", n & 0xFFFF)
    return struct.pack("<H", n)


def _build_pool(ax):
    n = len(ax.strings)
    offsets = []
    data = bytearray()
    for s in ax.strings:
        offsets.append(len(data))
        if ax.utf8:
            b = s.encode("utf-8", errors="surrogatepass")
            # char count (utf-16 code units) and byte count, each 1 or 2 bytes
            chars = len(s.encode("utf-16-le", errors="surrogatepass")) // 2
            if chars > 0x7F:
                data += bytes([((chars >> 8) & 0x7F) | 0x80, chars & 0xFF])
            else:
                data += bytes([chars])
            if len(b) > 0x7F:
                data += bytes([((len(b) >> 8) & 0x7F) | 0x80, len(b) & 0xFF])
            else:
                data += bytes([len(b)])
            data += b + b"\x00"
        else:
            enc = s.encode("utf-16-le", errors="surrogatepass")
            data += _encode_len_u16(len(enc) // 2) + enc + b"\x00\x00"
    while len(data) % 4:
        data += b"\x00"
    header_size = 28
    strings_start = header_size + 4 * n
    size = strings_start + len(data)
    out = struct.pack("<HHIIIIII", RES_STRING_POOL_TYPE, header_size, size,
                      n, 0, 0x100 if ax.utf8 else 0, strings_start, 0)
    out += struct.pack("<%dI" % n, *offsets)
    out += bytes(data)
    return out


def _build_resmap(ax):
    n = max(len(ax.resmap), len(ax.strings))
    ids = list(ax.resmap) + [0] * (n - len(ax.resmap))
    if n == 0:
        return b""
    return struct.pack("<HHI", RES_XML_RESOURCE_MAP_TYPE, 8, 8 + 4 * n) + struct.pack("<%dI" % n, *ids)


def _node_header(ctype, size, line, comment):
    return struct.pack("<HHIII", ctype, 16, size, line, comment if comment is not None else NO_INDEX)


def serialize(ax):
    body = bytearray()
    for nd in ax.nodes:
        if nd.kind == "start_ns":
            body += _node_header(RES_XML_START_NAMESPACE_TYPE, 24, nd.line, nd.comment)
            body += struct.pack("<II", nd.name, nd.ns)  # prefix, uri
        elif nd.kind == "end_ns":
            body += _node_header(RES_XML_END_NAMESPACE_TYPE, 24, nd.line, nd.comment)
            body += struct.pack("<II", nd.name, nd.ns)
        elif nd.kind == "start":
            attr_bytes = bytearray()
            for a in nd.attrs:
                attr_bytes += struct.pack("<IIIHBBI", a.ns, a.name, a.raw, 8, 0, a.data_type, a.data & 0xFFFFFFFF)
            attr_ext = struct.pack("<IIHHHHHH", nd.ns, nd.name, 20, 20, len(nd.attrs), 0, 0, 0)
            total = 16 + len(attr_ext) + len(attr_bytes)
            body += _node_header(RES_XML_START_ELEMENT_TYPE, total, nd.line, nd.comment)
            body += attr_ext + attr_bytes
        elif nd.kind == "end":
            body += _node_header(RES_XML_END_ELEMENT_TYPE, 24, nd.line, nd.comment)
            body += struct.pack("<II", nd.ns, nd.name)
        elif nd.kind == "cdata":
            body += _node_header(RES_XML_CDATA_TYPE, 28, nd.line, nd.comment)
            body += struct.pack("<II", nd.text, 8)  # data string idx, typedValue (size=8, res0=0, type=0, data=0)
        # cdata typedValue layout handled by padding zeros below
    pool = _build_pool(ax)
    resmap = _build_resmap(ax)
    header_size = 8
    total = header_size + len(pool) + len(resmap) + len(body)
    head = struct.pack("<HHI", RES_XML_TYPE, header_size, total)
    return head + pool + resmap + bytes(body)


# ----------------------------------------------------------------------------------------------
# DOM-ish helpers
# ----------------------------------------------------------------------------------------------

def find_child(ax, parent_name, child_name):
    """Return index of first start-element node named child_name directly inside parent_name."""
    depth = 0
    inside = False
    for i, nd in enumerate(ax.nodes):
        if nd.kind == "start":
            nm = ax.s(nd.name)
            if inside and depth == 0 and nm == child_name:
                return i
            if nm == parent_name and not inside:
                inside = True
                depth = 0
            elif inside:
                depth += 1
        elif nd.kind == "end" and inside:
            if depth == 0:
                inside = False
            else:
                depth -= 1
    return -1


def find_end_of(ax, start_idx):
    depth = 0
    for i in range(start_idx, len(ax.nodes)):
        nd = ax.nodes[i]
        if nd.kind == "start":
            depth += 1
        elif nd.kind == "end":
            depth -= 1
            if depth == 0:
                return i
    raise ValueError("unbalanced start element at %d" % start_idx)